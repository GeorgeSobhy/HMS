using AutoMapper;
using HMS.Entities.Entities;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;
using HMS.Models.Responses.User_Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Pattern.UnitOfWork;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace HMS.Services.Services;

public class RoomService : IRoomService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public RoomService(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResult<AdminRoomResponse?>> AdminPaginatedListAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _unitOfWork.RoomRepository
            .Queryable()
            .AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var mappedItems = items.Select(_mapper.Map<AdminRoomResponse>).ToList();

        return new PaginatedResult<AdminRoomResponse?>
        {
            Items = mappedItems,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ICollection<AdminRoomResponse>> AdminGetAll()
    {
        return await _unitOfWork.RoomRepository
            .Queryable()
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new AdminRoomResponse
            {
                Id = x.Id,
                Name = x.Name,
            })
            .ToListAsync();
    }

    public async Task<AdminRoomResponse?> AdminGetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.RoomRepository
            .GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Room with id {id} not found.");

        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> AdminCreateAsync(CreateRoomRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));



        var entity = _mapper.Map<Room>(request);


        await _unitOfWork.RoomRepository.AddAsync(entity);
        var result = await _unitOfWork.SaveChangesAsync();

        if (result <= 0)
            throw new InvalidOperationException("Failed to create Room.");


        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> AdminUpdateAsync(
        Guid id,
        UpdateRoomRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var entity = await _unitOfWork.RoomRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Room with id {id} not found.");

        _mapper.Map(request, entity);


        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> AdminDeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.RoomRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Room with id {id} not found.");

        await _unitOfWork.RoomRepository.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();


        return _mapper.Map<AdminRoomResponse>(entity);
    }
    public async Task<List<BookingResponse>> GetAllOnADay(Guid roomId, DateOnly beginningDate)
    {
        var dayStart = beginningDate.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        return await _unitOfWork.BookingRepository
            .Queryable(booking =>
                booking.RoomId == roomId &&
                booking.StartDateTime < dayEnd &&
                booking.EndDateTime > dayStart &&
                booking.Status != Settings.Enums.BookingStatus.Cancelled &&
                !booking.IsDeleted)
            .AsNoTracking()
            .OrderBy(booking => booking.StartDateTime)
            .Select(booking => new BookingResponse
            {
                Id = booking.Id,
                Title = booking.Title,
                BookingAgentUsername = booking.BookingAgent.UserName,
                StartDateTime = booking.StartDateTime,
                EndDateTime = booking.EndDateTime
            })
            .ToListAsync();
    }
    public async Task<PaginatedResult<RoomResponse>> PaginatedListAsync(
        int pageNumber,
        int pageSize)
    {
        var now = DateTime.Now;
        var occupiedRoomIds = _unitOfWork.BookingRepository
            .Queryable(booking =>
                booking.StartDateTime <= now &&
                booking.EndDateTime > now &&
                booking.Status != Settings.Enums.BookingStatus.Cancelled &&
                !booking.IsDeleted)
            .Select(booking => booking.RoomId);

        var query = _unitOfWork.RoomRepository
            .Queryable(room => !room.IsDeleted)
            .AsNoTracking()
            .OrderBy(x => x.Name);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new RoomResponse
            {
                Id = x.Id,
                Name = x.Name,
                Capacity = x.Capacity,
                Floor = x.Floor,
                IsAvailableNow = !occupiedRoomIds.Contains(x.Id)
            })
            .ToListAsync();
        return new PaginatedResult<RoomResponse>
        {
            Items = items,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

}

public interface IRoomService
{
    Task<List<BookingResponse>> GetAllOnADay(Guid roomId, DateOnly beginningDate);
    Task<AdminRoomResponse?> AdminGetByIdAsync(Guid id);
    Task<PaginatedResult<AdminRoomResponse?>> AdminPaginatedListAsync(int pageNumber, int pageSize);
    Task<ICollection<AdminRoomResponse>> AdminGetAll();
    Task<AdminRoomResponse> AdminCreateAsync(CreateRoomRequest request);
    Task<AdminRoomResponse> AdminUpdateAsync(Guid id, UpdateRoomRequest request);
    Task<AdminRoomResponse> AdminDeleteAsync(Guid id);
    Task<PaginatedResult<RoomResponse>> PaginatedListAsync(
        int pageNumber,
        int pageSize);
}
