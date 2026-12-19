using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Security.Claims;
using HMS.Data.ApplicationContext;
using HMS.Entities.BluePrint;

namespace HMS.Repository.Repository;

public class GenericRepository<T> : IGenericRepository<T>
    where T : class, IDeletedEntity, IAuditEntity
{
    protected readonly HMSDbContext Context;
    protected readonly DbSet<T> DbSet;
    protected readonly IHttpContextAccessor HttpContextAccessor;
    protected readonly IConfigurationProvider MapperConfig;

    public GenericRepository(
        HMSDbContext context,
        IHttpContextAccessor httpContextAccessor,
        IConfigurationProvider mapperConfig)
    {
        Context = context;
        HttpContextAccessor = httpContextAccessor;
        MapperConfig = mapperConfig;
        DbSet = context.Set<T>();
    }

    private string CurrentUser =>
        HttpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) ?? "N/A";

    public async Task<T> AddAsync(T entity)
    {
        entity.CreationDate = DateTime.UtcNow;
        entity.CreationUser = CurrentUser;

        await DbSet.AddAsync(entity);

        return entity;
    }

    public async Task<IEnumerable<T>> AddRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default)
    {
        var list = entities.ToList();

        foreach (var entity in list)
        {
            entity.CreationDate = DateTime.UtcNow;
            entity.CreationUser = CurrentUser;
        }

        await DbSet.AddRangeAsync(list, cancellationToken);

        return list;
    }

    public Task<T> UpdateAsync(T entity)
    {
        entity.ModificationDate = DateTime.UtcNow;
        entity.ModificationUser = CurrentUser;

        DbSet.Update(entity);

        return Task.FromResult(entity);
    }

    public Task<bool> Remove(T entity)
    {
        entity.IsDeleted = true;
        entity.DeletionDate = DateTime.UtcNow;
        entity.DeletionUser = CurrentUser;

        DbSet.Update(entity);

        return Task.FromResult(true);
    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> expression)
    {
        return await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(expression);
    }

    public T? Get(Expression<Func<T, bool>> expression)
    {
        return DbSet
            .AsNoTracking()
            .FirstOrDefault(expression);
    }

    public IQueryable<T> Queryable()
    {
        return DbSet.AsQueryable();
    }

    public IQueryable<T> Queryable(Expression<Func<T, bool>> expression)
    {
        return DbSet.Where(expression);
    }

    public IQueryable<TDto> Query<TDto>()
    {
        return DbSet.ProjectTo<TDto>(MapperConfig);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await DbSet
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync(
        params Expression<Func<T, object>>[] includeExpressions)
    {
        IQueryable<T> query = DbSet;

        foreach (var include in includeExpressions)
        {
            query = query.Include(include);
        }

        return await query
            .AsNoTracking()
            .ToListAsync();
    }

    public IQueryable<T> Include(
        Expression<Func<T, bool>> filter,
        params Expression<Func<T, object>>[] includeExpressions)
    {
        IQueryable<T> query = DbSet.Where(filter);

        foreach (var include in includeExpressions)
        {
            query = query.Include(include);
        }

        return query;
    }

    public async Task<T?> GetByIdAsync(
        Guid id,
        params Expression<Func<T, object>>[] includeExpressions)
    {
        if (includeExpressions == null || includeExpressions.Length == 0)
        {
            return await DbSet.FindAsync(id);
        }

        IQueryable<T> query = DbSet;

        foreach (var include in includeExpressions)
        {
            query = query.Include(include);
        }

        return await query
            .AsNoTracking()
            .FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        var entity = await DbSet.FindAsync(id);

        if (entity == null)
            return;

        entity.IsDeleted = true;
        entity.DeletionDate = DateTime.UtcNow;
        entity.DeletionUser = CurrentUser;

        DbSet.Update(entity);
    }

    public async Task<IEnumerable<T>> ExecuteQueriesAsync(
        string sql,
        params object[] parameters)
    {
        return await DbSet
            .FromSqlRaw(sql, parameters)
            .ToListAsync();
    }

    public async Task<List<T>> ExecuteQueryAsync(
        string sql,
        params object[] parameters)
    {
        return await DbSet
            .FromSqlRaw(sql, parameters)
            .ToListAsync();
    }
}


public interface IGenericRepository<T>
{
    Task<T> AddAsync(T entity);

    Task<IEnumerable<T>> AddRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default);

    Task<T> UpdateAsync(T entity);

    Task<bool> Remove(T entity);

    Task<T?> GetAsync(Expression<Func<T, bool>> expression);

    T? Get(Expression<Func<T, bool>> expression);

    IQueryable<T> Queryable();

    IQueryable<T> Queryable(Expression<Func<T, bool>> expression);

    IQueryable<T> Include(
        Expression<Func<T, bool>> filter,
        params Expression<Func<T, object>>[] includeExpressions);

    IQueryable<TDto> Query<TDto>();

    Task<IEnumerable<T>> GetAllAsync();

    Task<IEnumerable<T>> GetAllAsync(
        params Expression<Func<T, object>>[] includeExpressions);

    Task<T?> GetByIdAsync(
        Guid id,
        params Expression<Func<T, object>>[] includeExpressions);

    Task DeleteByIdAsync(Guid id);

    Task<IEnumerable<T>> ExecuteQueriesAsync(
        string sql,
        params object[] parameters);

    Task<List<T>> ExecuteQueryAsync(
        string sql,
        params object[] parameters);
}