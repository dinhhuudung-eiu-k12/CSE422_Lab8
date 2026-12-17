using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FitnessCenter.Infrastructure.Repositories;

public sealed class MemberRepository : EfRepository<Member>, IMemberRepository
{
    public MemberRepository(FitnessCenterDbContext context) : base(context)
    {
    }

    public async Task<Member?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Members
            .Include(m => m.Bookings)
                .ThenInclude(b => b.FitnessClass)
                    .ThenInclude(c => c!.Trainer)
            .Include(m => m.Payments)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> SearchAsync(string? query, CancellationToken cancellationToken = default)
    {
        IQueryable<Member> members = Context.Members
            .AsNoTracking()
            .Include(m => m.Bookings);

        if (!string.IsNullOrWhiteSpace(query))
        {
            string normalized = query.Trim().ToLowerInvariant();
            members = members.Where(m =>
                m.FullName.ToLower().Contains(normalized) ||
                m.MemberCode.ToLower().Contains(normalized));
        }

        return await members.OrderBy(m => m.MemberCode).ToListAsync(cancellationToken);
    }

    public async Task<bool> MemberCodeExistsAsync(
        string memberCode,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await Context.Members.AnyAsync(
            m => m.MemberCode == memberCode && (!excludeId.HasValue || m.Id != excludeId.Value),
            cancellationToken);
    }
}

public sealed class FitnessClassRepository : EfRepository<FitnessClass>, IFitnessClassRepository
{
    public FitnessClassRepository(FitnessCenterDbContext context) : base(context)
    {
    }

    public async Task<FitnessClass?> GetWithBookingsAndTrainerAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.FitnessClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
                .ThenInclude(b => b.Member)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<FitnessClass>> GetAllWithTrainerAndBookingsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.FitnessClasses
            .AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .OrderBy(c => c.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FitnessClass>> FilterAsync(
        int? trainerId,
        DateTime? date,
        CancellationToken cancellationToken = default)
    {
        IQueryable<FitnessClass> query = Context.FitnessClasses
            .AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.Bookings);

        if (trainerId.HasValue)
        {
            query = query.Where(c => c.TrainerId == trainerId.Value);
        }

        if (date.HasValue)
        {
            DateTime dayStart = date.Value.Date;
            DateTime dayEnd = dayStart.AddDays(1);
            query = query.Where(c => c.StartTime >= dayStart && c.StartTime < dayEnd);
        }

        return await query.OrderBy(c => c.StartTime).ToListAsync(cancellationToken);
    }

    public async Task<bool> ClassCodeExistsAsync(
        string classCode,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await Context.FitnessClasses.AnyAsync(
            c => c.ClassCode == classCode && (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);
    }
}

public sealed class BookingRepository : EfRepository<Booking>, IBookingRepository
{
    public BookingRepository(FitnessCenterDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Bookings
            .AsNoTracking()
            .Include(b => b.Member)
            .Include(b => b.FitnessClass)
                .ThenInclude(c => c!.Trainer)
            .OrderByDescending(b => b.BookedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Booking?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Bookings
            .Include(b => b.Member)
            .Include(b => b.FitnessClass)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetMemberConfirmedBookingsAsync(
        int memberId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Bookings
            .AsNoTracking()
            .Include(b => b.FitnessClass)
            .Where(b => b.MemberId == memberId && b.Status == BookingStatus.Confirmed)
            .ToListAsync(cancellationToken);
    }
}
