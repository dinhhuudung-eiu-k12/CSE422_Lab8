using FitnessCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessCenter.Infrastructure.Persistence;

public sealed class FitnessCenterDbContext : DbContext
{
    public FitnessCenterDbContext(DbContextOptions<FitnessCenterDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<FitnessClass> FitnessClasses => Set<FitnessClass>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.MemberCode).IsRequired().HasMaxLength(30);
            entity.Property(m => m.FullName).IsRequired().HasMaxLength(120);
            entity.Property(m => m.Email).IsRequired().HasMaxLength(150);
            entity.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(30);
            entity.HasIndex(m => m.MemberCode).IsUnique();
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.FullName).IsRequired().HasMaxLength(120);
            entity.Property(t => t.Email).IsRequired().HasMaxLength(150);
            entity.Property(t => t.PhoneNumber).IsRequired().HasMaxLength(30);
            entity.Property(t => t.Specialization).IsRequired().HasMaxLength(100);
            entity.Property(t => t.CertificationCode).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<FitnessClass>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.ClassCode).IsRequired().HasMaxLength(30);
            entity.Property(c => c.Title).IsRequired().HasMaxLength(150);
            entity.HasIndex(c => c.ClassCode).IsUnique();
            entity.HasOne(c => c.Trainer)
                .WithMany(t => t.Classes)
                .HasForeignKey(c => c.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.HasOne(b => b.Member)
                .WithMany(m => m.Bookings)
                .HasForeignKey(b => b.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(b => b.FitnessClass)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.FitnessClassId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.BaseAmount).HasPrecision(18, 2);
            entity.Property(p => p.DiscountAmount).HasPrecision(18, 2);
            entity.Property(p => p.FinalAmount).HasPrecision(18, 2);
            entity.Property(p => p.AppliedRule).IsRequired().HasMaxLength(60);
            entity.HasOne(p => p.Member)
                .WithMany(m => m.Payments)
                .HasForeignKey(p => p.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
