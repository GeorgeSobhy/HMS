using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Pattern.UnitOfWork;
using HMS.Entities.Entities;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;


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

    public async Task<PaginatedResult<AdminRoomResponse?>> PaginatedListAsync(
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

    public async Task<ICollection<AdminRoomResponse>> GetAll()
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

    public async Task<AdminRoomResponse?> GetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.RoomRepository
            .GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Room with id {id} not found.");

        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> CreateAsync(CreateRoomRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));



        var entity = _mapper.Map<Room>(request);


        await _unitOfWork.RoomRepository.AddAsync(entity);
        var result = await _unitOfWork.SaveChangesAsync();

        if (result <=0)
            throw new InvalidOperationException("Failed to create Room.");


        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> UpdateAsync(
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

    public async Task<AdminRoomResponse> DeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.RoomRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"Room with id {id} not found.");

        await _unitOfWork.RoomRepository.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();
        

        return _mapper.Map<AdminRoomResponse>(entity);
    }
    public async Task<List<AdminRoomResponse>> GetAllOnADay(Guid Id,DateOnly beginningDate)
    {
        return _unitOfWork.BookingRepository
            .Queryable(r => r.Id == Id && DateOnly.FromDateTime(r.CreatedAt) == beginningDate)
            .Select(_mapper.Map<AdminRoomResponse>)
            .ToList();
    }

}

public interface IRoomService
{
    Task<List<AdminRoomResponse>> GetAllOnADay(Guid Id,DateOnly beginningDate);
    Task<AdminRoomResponse?> GetByIdAsync(Guid id);
    Task<PaginatedResult<AdminRoomResponse?>> PaginatedListAsync(int pageNumber, int pageSize);
    Task<ICollection<AdminRoomResponse>> GetAll();
    Task<AdminRoomResponse> CreateAsync(CreateRoomRequest request);
    Task<AdminRoomResponse> UpdateAsync(Guid id, UpdateRoomRequest request);
    Task<AdminRoomResponse> DeleteAsync(Guid id);
}
