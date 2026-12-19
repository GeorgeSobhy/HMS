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

    public async Task<PaginatedResult<AdminCityResponse?>> PaginatedListAsync(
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

        var mappedItems = items.Select(_mapper.Map<AdminCityResponse>).ToList();

        return new PaginatedResult<AdminCityResponse?>
        {
            Items = mappedItems,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ICollection<AdminCityResponse>> GetAll()
    {
        return await _unitOfWork.CityRepository
            .Queryable()
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new AdminCityResponse
            {
                Id = x.Id,
                Name = x.Name,
                NameAr = x.NameAr,
                Description = x.Description,
                DescriptionAr = x.DescriptionAr
            })
            .ToListAsync();
    }

    public async Task<AdminCityResponse?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.CityRepository
            .GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        return _mapper.Map<AdminCityResponse>(entity);
    }

    public async Task<AdminCityResponse> CreateAsync(CreateCityRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var entity = _mapper.Map<City>(request);


        await _unitOfWork.CityRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        if (entity.Id <= 0)
            throw new InvalidOperationException("Failed to create City.");


        return _mapper.Map<AdminCityResponse>(entity);
    }

    public async Task<AdminCityResponse> UpdateAsync(
        int id,
        UpdateCityRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var entity = await _unitOfWork.CityRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        _mapper.Map(request, entity);


        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<AdminCityResponse>(entity);
    }

    public async Task<AdminCityResponse> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.CityRepository.GetByIdAsync(id);

        if (entity == null)
            throw new BadHttpRequestException($"City with id {id} not found.");

        await _unitOfWork.CityRepository.DeleteByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();
        

        return _mapper.Map<AdminCityResponse>(entity);
    }
}

public interface ICityService
{
    Task<AdminCityResponse?> GetByIdAsync(int id);
    Task<PaginatedResult<AdminCityResponse?>> PaginatedListAsync(int pageNumber, int pageSize);
    Task<ICollection<AdminCityResponse>> GetAll();
    Task<AdminCityResponse> CreateAsync(CreateCityRequest request);
    Task<AdminCityResponse> UpdateAsync(int id, UpdateCityRequest request);
    Task<AdminCityResponse> DeleteAsync(int id);
}
