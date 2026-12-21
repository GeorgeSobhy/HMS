using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Pattern.UnitOfWork;
using HMS.Entities.Entities;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;
using HMS.Services.Exceptions;
using System.Data;
using System.Security.Claims;


namespace HMS.Services.Services;

public class BookingService : IBookingService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IValidator<CreateBookingRequest> _createBookingValidator;
    private readonly IValidator<UpdateBookingRequest> _updateBookingValidator;

    public BookingService(
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor,
        IValidator<CreateBookingRequest> createBookingValidator,
        IValidator<UpdateBookingRequest> updateBookingValidator)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
        _createBookingValidator = createBookingValidator;
        _updateBookingValidator = updateBookingValidator;
    }

    public async Task<PaginatedResult<AdminBookingResponse?>> PaginatedListAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _unitOfWork.BookingRepository
            .Queryable()
            .AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var mappedItems = items.Select(_mapper.Map<AdminBookingResponse>).ToList();

        return new PaginatedResult<AdminBookingResponse?>
        {
            Items = mappedItems,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ICollection<AdminBookingResponse>> GetAll()
    {
        return await _unitOfWork.BookingRepository
            .Queryable()
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new AdminBookingResponse
            {
                Id = x.Id,
                Title = x.Title,
            })
            .ToListAsync();
    }

    public async Task<AdminBookingResponse?> GetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.BookingRepository
            .GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Booking with id {id} not found.");

        var response = _mapper.Map<AdminBookingResponse>(entity);
        response.BookingAgentUsername = GetBookingAgentUsername() ?? await GetBookingAgentUsernameAsync(entity!.Id);
        return response;
    }

    public async Task<AdminBookingResponse> CreateAsync(CreateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        await _createBookingValidator.ValidateAndThrowAsync(request);

        AppBooking? entity = null;
        var bookingAgentId = _httpContextAccessor.HttpContext?.User.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(bookingAgentId))
            throw new GenericException("Authentication is required to create a booking.", StatusCodes.Status401Unauthorized);

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            if (!await RoomExistsAsync(request.RoomId))
                throw new BadHttpRequestException($"Room with id {request.RoomId} not found.");

            if (await HasOverlappingBookingAsync(
                    request.RoomId, request.StartDateTime, request.EndDateTime))
                throw new GenericException(
                    "The room is not available for the selected date and time.",
                    StatusCodes.Status409Conflict);

            entity = new AppBooking
            {
                Id = Guid.NewGuid(),
                RoomId = request.RoomId,
                Title = request.Title!,
                StartDateTime = request.StartDateTime,
                EndDateTime = request.EndDateTime,
                BookingAgentId = bookingAgentId,
                Status = Settings.Enums.BookingStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.BookingRepository.AddAsync(entity);
        }, IsolationLevel.Serializable);

        var response = _mapper.Map<AdminBookingResponse>(entity);
        response.BookingAgentUsername = GetBookingAgentUsername() ?? await GetBookingAgentUsernameAsync(entity!.Id);
        return response;
    }

    public async Task<AdminBookingResponse> UpdateAsync(
        Guid id,
        UpdateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        await _updateBookingValidator.ValidateAndThrowAsync(request);

        AppBooking? entity = null;
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            entity = await _unitOfWork.BookingRepository.GetByIdAsync(id);

            if (entity == null)
                throw new BadHttpRequestException($"Booking with id {id} not found.");

            if (!await RoomExistsAsync(request.RoomId))
                throw new BadHttpRequestException($"Room with id {request.RoomId} not found.");

            if (await HasOverlappingBookingAsync(
                    request.RoomId, request.StartDateTime, request.EndDateTime, id))
                throw new GenericException(
                    "The room is not available for the selected date and time.",
                    StatusCodes.Status409Conflict);

            entity.RoomId = request.RoomId;
            entity.Title = request.Title!;
            entity.StartDateTime = request.StartDateTime;
            entity.EndDateTime = request.EndDateTime;
        }, IsolationLevel.Serializable);

        var response = _mapper.Map<AdminBookingResponse>(entity);
        response.BookingAgentUsername = await GetBookingAgentUsernameAsync(entity!.Id);
        return response;
    }

    public async Task<AdminBookingResponse> DeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.BookingRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Booking with id {id} not found.");

        await _unitOfWork.BookingRepository.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();
        

        return _mapper.Map<AdminBookingResponse>(entity);
    }
    public async Task<AdminBookingResponse> CancelAsync(Guid id)
    {
        var entity = await _unitOfWork.BookingRepository.GetByIdAsync(id);
        if (entity == null)
            throw new BadHttpRequestException($"Booking with id {id} not found.");
        entity.Status = Settings.Enums.BookingStatus.Cancelled;
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<AdminBookingResponse>(entity);
    }
    private Task<bool> RoomExistsAsync(Guid roomId)
    {
        return _unitOfWork.RoomRepository
            .Queryable(room => room.Id == roomId && !room.IsDeleted)
            .AnyAsync();
    }

    private Task<string?> GetBookingAgentUsernameAsync(Guid bookingId)
    {
        return _unitOfWork.BookingRepository
            .Queryable(booking => booking.Id == bookingId)
            .Select(booking => booking.BookingAgent.UserName)
            .SingleOrDefaultAsync();
    }

    private string? GetBookingAgentUsername()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue("username");
    }

    private Task<bool> HasOverlappingBookingAsync(
        Guid roomId,
        DateTime startDateTime,
        DateTime endDateTime,
        Guid? excludedBookingId = null)
    {
        return _unitOfWork.BookingRepository
            .Queryable(booking =>
                booking.RoomId == roomId &&
                (!excludedBookingId.HasValue || booking.Id != excludedBookingId.Value) &&
                booking.StartDateTime < endDateTime &&
                booking.EndDateTime > startDateTime &&
                booking.Status != Settings.Enums.BookingStatus.Cancelled &&
                !booking.IsDeleted)
            .AnyAsync();
    }
}

public interface IBookingService
{
    Task<AdminBookingResponse?> GetByIdAsync(Guid id);
    Task<PaginatedResult<AdminBookingResponse?>> PaginatedListAsync(int pageNumber, int pageSize);
    Task<ICollection<AdminBookingResponse>> GetAll();
    Task<AdminBookingResponse> CreateAsync(CreateBookingRequest request);
    Task<AdminBookingResponse> UpdateAsync(Guid id, UpdateBookingRequest request);
    Task<AdminBookingResponse> DeleteAsync(Guid id);
    Task<AdminBookingResponse> CancelAsync(Guid id);

}
