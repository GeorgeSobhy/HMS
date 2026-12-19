using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Pattern.UnitOfWork;
using HMS.Entities.Entities;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;


namespace HMS.Services.Services;

public class BookingService : IBookingService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public BookingService(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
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

        return _mapper.Map<AdminBookingResponse>(entity);
    }

    public async Task<AdminBookingResponse> CreateAsync(CreateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (!await CheckIfTheRoomAvailableOnDateTime(request.RoomId, request.StartDateTime, request.EndDateTime))
            throw new InvalidOperationException("The room is not available for the selected date and time.");

        var entity = _mapper.Map<Room>(request);


        await _unitOfWork.RoomRepository.AddAsync(entity);
        var result = await _unitOfWork.SaveChangesAsync();

        if (result <=0)
            throw new InvalidOperationException("Failed to create Room.");


        return _mapper.Map<AdminBookingResponse>(entity);
    }

    public async Task<AdminBookingResponse> UpdateAsync(
        Guid id,
        UpdateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (!await CheckIfTheRoomAvailableOnDateTime(request.RoomId, request.StartDateTime, request.EndDateTime))
            throw new InvalidOperationException("The room is not available for the selected date and time.");

        var entity = await _unitOfWork.BookingRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Booking with id {id} not found.");

        _mapper.Map(request, entity);


        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AdminBookingResponse>(entity);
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
    private async Task<bool> CheckIfTheRoomAvailableOnDateTime(Guid roomId, DateTime startDateTime, DateTime endDateTime)
    {
        if(endDateTime> startDateTime)
            throw new InvalidOperationException("End date and time must be greater than start date and time.");

        if(endDateTime-startDateTime > TimeSpan.FromHours(4))
            throw new InvalidOperationException("Booking duration cannot exceed 4 hours.");
        if(startDateTime < DateTime.Now)
            throw new InvalidOperationException("Booking cannot be made for past date and time.");
        if(startDateTime.Date != endDateTime.Date)
            throw new InvalidOperationException("Booking must start and end on the same day.");
        if(startDateTime.Hour < 8 || endDateTime.Hour > 20)
            throw new InvalidOperationException("Booking must be within working hours (8 AM to 8 PM).");

        var overlappingBookings = await _unitOfWork.BookingRepository
            .Queryable(b => b.RoomId == roomId &&
                            b.StartDateTime <= endDateTime && 
                            b.EndDateTime > startDateTime &&
                            b.Status != Settings.Enums.BookingStatus.Cancelled&&

                       )
            .ToListAsync();
        return !overlappingBookings.Any();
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
