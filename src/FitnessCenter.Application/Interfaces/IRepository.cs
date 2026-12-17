using System.Linq.Expressions;
using FitnessCenter.Domain.Entities;

namespace FitnessCenter.Application.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Member>> SearchAsync(string? query, CancellationToken cancellationToken = default);
    Task<bool> MemberCodeExistsAsync(string memberCode, int? excludeId = null, CancellationToken cancellationToken = default);
}

public interface IFitnessClassRepository : IRepository<FitnessClass>
{
    Task<FitnessClass?> GetWithBookingsAndTrainerAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FitnessClass>> GetAllWithTrainerAndBookingsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FitnessClass>> FilterAsync(int? trainerId, DateTime? date, CancellationToken cancellationToken = default);
    Task<bool> ClassCodeExistsAsync(string classCode, int? excludeId = null, CancellationToken cancellationToken = default);
}

public interface IBookingRepository : IRepository<Booking>
{
    Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
    Task<Booking?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> GetMemberConfirmedBookingsAsync(int memberId, CancellationToken cancellationToken = default);
}
