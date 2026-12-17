using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Records;
using Microsoft.EntityFrameworkCore;

namespace FitnessCenter.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        FitnessCenterDbContext context,
        IFeeCalculationService feeCalculationService,
        IFitnessCenterLogger logger)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Trainers.AnyAsync())
        {
            return;
        }

        var trainers = new List<Trainer>
        {
            new("Nguyen Minh Anh", "minhanh@fitcenter.vn", "0901234501", "Yoga & Mobility", "CERT-YOGA-101"),
            new("Tran Quoc Bao", "quocbao@fitcenter.vn", "0901234502", "HIIT & Conditioning", "CERT-HIIT-204"),
            new("Le Thu Ha", "thuha@fitcenter.vn", "0901234503", "Strength & Pilates", "CERT-STR-309")
        };

        await context.Trainers.AddRangeAsync(trainers);
        await context.SaveChangesAsync();

        DateTime today = DateTime.Today;

        var members = new List<Member>
        {
            new("MEM001", "Pham Hoang Nam", "hoangnam@email.com", "0912000101", PlanType.Basic, today.AddDays(-10), 3, true),
            new("MEM002", "Vo Thi Lan", "thilan@email.com", "0912000102", PlanType.Standard, today.AddDays(-20), 6, true),
            new("MEM003", "Dang Gia Huy", "giahuy@email.com", "0912000103", PlanType.Vip, today.AddDays(-5), 12, true),
            new("MEM004", "Bui Khanh Linh", "khanhlinh@email.com", "0912000104", PlanType.Basic, today.AddMonths(-4), 1, false)
        };

        await context.Members.AddRangeAsync(members);
        await context.SaveChangesAsync();

        int[] durations = [3, 6, 12, 1];
        for (int i = 0; i < members.Count; i++)
        {
            FeeBreakdown fee = feeCalculationService.CalculateFee(members[i].PlanType, durations[i]);
            var payment = new Payment(
                members[i].Id,
                members[i].PlanType,
                durations[i],
                fee.BaseAmount,
                fee.DiscountAmount,
                fee.FinalAmount,
                fee.AppliedRule);
            await context.Payments.AddAsync(payment);
        }

        await context.SaveChangesAsync();

        DateTime tomorrow = today.AddDays(1);
        DateTime dayAfter = today.AddDays(2);

        var classes = new List<FitnessClass>
        {
            new("CLS101", "Morning Vinyasa Yoga", trainers[0].Id, tomorrow.AddHours(7), tomorrow.AddHours(8), 12),
            new("CLS102", "Peak Evening HIIT Burn", trainers[1].Id, tomorrow.AddHours(18), tomorrow.AddHours(19), 15),
            new("CLS103", "Core Pilates Express", trainers[2].Id, tomorrow.AddHours(18).AddMinutes(30), tomorrow.AddHours(19).AddMinutes(30), 10),
            new("CLS104", "Small Group Power Lifting", trainers[2].Id, dayAfter.AddHours(17), dayAfter.AddHours(18), 2)
        };

        await context.FitnessClasses.AddRangeAsync(classes);
        await context.SaveChangesAsync();

        var bookings = new List<Booking>
        {
            new(members[0].Id, classes[0].Id),
            new(members[1].Id, classes[1].Id),
            new(members[2].Id, classes[1].Id),
            new(members[2].Id, classes[3].Id)
        };

        await context.Bookings.AddRangeAsync(bookings);
        await context.SaveChangesAsync();

        logger.LogInfo("DbInitializer", "Seeded initial trainers, members, payments, classes, and bookings.");
    }
}
