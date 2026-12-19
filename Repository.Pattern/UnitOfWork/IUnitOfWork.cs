using System.Data;
using HMS.Entities.Entities;


using HMS.Repository.Repository;

namespace Repository.Pattern.UnitOfWork;

public interface IUnitOfWork : IDisposable
{

    int SaveChanges();

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    Task<bool> CommitAsync(
        CancellationToken cancellationToken = default);

    Task RollbackAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes <paramref name="operation"/> inside a transaction using EF's
    /// execution strategy, which is required when SqlServerRetryingExecutionStrategy
    /// is configured.
    /// </summary>
    Task ExecuteInTransactionAsync(
        Func<Task> operation,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);

    
    IGenericRepository<AppBooking> BookingRepository { get; }
    IGenericRepository<Room> RoomRepository { get; }

}
