using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Pattern.UnitOfWork;
using HMS.Entities.Entities;
using HMS.Models.Requests.CreateRequests;
using HMS.Models.Requests.UpdateRequests;
using HMS.Models.Responses;


namespace HMS.Services.Services;

public class CityService : ICityService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public CityService(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResult<AdminRoomResponse?>> PaginatedListAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _unitOfWork.CityRepository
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
        return await _unitOfWork.CityRepository
            .Queryable()
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new AdminRoomResponse
            {
                Id = x.Id,
                Name = x.Name,
                NameAr = x.NameAr,
                Description = x.Description,
                DescriptionAr = x.DescriptionAr
            })
            .ToListAsync();
    }

    public async Task<AdminRoomResponse?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.CityRepository
            .GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> CreateAsync(CreateBookingRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var entity = _mapper.Map<City>(request);


        await _unitOfWork.CityRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        if (entity.Id <= 0)
            throw new InvalidOperationException("Failed to create City.");


        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> UpdateAsync(
        int id,
        UpdateRoomRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var entity = await _unitOfWork.CityRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        _mapper.Map(request, entity);


        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AdminRoomResponse>(entity);
    }

    public async Task<AdminRoomResponse> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.CityRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        await _unitOfWork.CityRepository.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();
        

        return _mapper.Map<AdminRoomResponse>(entity);
    }
}

public interface ICityService
{
    Task<AdminRoomResponse?> GetByIdAsync(int id);
    Task<PaginatedResult<AdminRoomResponse?>> PaginatedListAsync(int pageNumber, int pageSize);
    Task<ICollection<AdminRoomResponse>> GetAll();
    Task<AdminRoomResponse> CreateAsync(CreateBookingRequest request);
    Task<AdminRoomResponse> UpdateAsync(int id, UpdateRoomRequest request);
    Task<AdminRoomResponse> DeleteAsync(int id);
}
