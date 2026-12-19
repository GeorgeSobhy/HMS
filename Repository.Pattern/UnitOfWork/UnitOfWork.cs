using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using HMS.Data.ApplicationContext;
using HMS.Entities.Entities;


using HMS.Repository.Repository;

namespace Repository.Pattern.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly HMSDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfigurationProvider _mapperConfig;
    private readonly IMemoryCache _cache;
    private IDbContextTransaction? _transaction;

   
    private IGenericRepository<AppBooking>? _bookingRepository;
    private IGenericRepository<Room>? _roomRepository;
    private bool _disposed;

    public UnitOfWork(
        HMSDbContext context,
        IHttpContextAccessor httpContextAccessor,
        IConfigurationProvider mapperConfig,
        IMemoryCache cache)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _mapperConfig = mapperConfig;
        _cache = cache;
    }

    #region Repositories

  
    public IGenericRepository<AppBooking> BookingRepository =>
        _bookingRepository ??=
            new GenericRepository<AppBooking>(_context, _httpContextAccessor, _mapperConfig);
    public IGenericRepository<Room> RoomRepository =>
    _roomRepository ??=
        new GenericRepository<Room>(_context, _httpContextAccessor, _mapperConfig);


    #endregion
    #region Save Changes

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Transactions

    public async Task BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
            return;

        _transaction = await _context.Database.BeginTransactionAsync(
            isolationLevel,
            cancellationToken);
    }

    public async Task<bool> CommitAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            return false;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);

            await _transaction.CommitAsync(cancellationToken);

            return true;
        }
        catch
        {
            await _transaction.RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            return;

        await _transaction.RollbackAsync(cancellationToken);

        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task ExecuteInTransactionAsync(
        Func<Task> operation,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(
                isolationLevel, cancellationToken);
            try
            {
                await operation();
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });
    }

    #endregion

    #region Dispose

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            _transaction?.Dispose();
            _context.Dispose();
        }

        _disposed = true;
    }

    #endregion
}
