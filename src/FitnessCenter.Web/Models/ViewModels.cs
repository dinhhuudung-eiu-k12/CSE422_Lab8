using System.ComponentModel.DataAnnotations;
using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Web.Models;

public sealed class DashboardViewModel
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ScheduledClasses { get; set; }
    public int ConfirmedBookings { get; set; }
    public IReadOnlyList<FitnessClass> UpcomingClasses { get; set; } = [];
    public IReadOnlyList<NotificationMessage> RecentNotifications { get; set; } = [];
}

public sealed class MemberCreateViewModel
{
    [Required]
    [StringLength(30)]
    public string MemberCode { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 8)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public PlanType PlanType { get; set; } = PlanType.Basic;

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Range(1, 36)]
    public int DurationMonths { get; set; } = 3;

    public string DiscountStrategyName { get; set; } = "Standard";
}

public sealed class MemberEditViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string MemberCode { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 8)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public PlanType PlanType { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }
}

public sealed class FitnessClassFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string ClassCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a trainer.")]
    public int TrainerId { get; set; }

    [Required]
    public DateTime StartTime { get; set; } = DateTime.Today.AddDays(1).AddHours(18);

    [Required]
    public DateTime EndTime { get; set; } = DateTime.Today.AddDays(1).AddHours(19);

    [Range(1, 200)]
    public int Capacity { get; set; } = 15;
}

public sealed class ClassListViewModel
{
    public int? SelectedTrainerId { get; set; }
    public DateTime? SelectedDate { get; set; }
    public IReadOnlyList<Trainer> Trainers { get; set; } = [];
    public IReadOnlyList<FitnessClass> Classes { get; set; } = [];
}

public sealed class CreateBookingViewModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a member.")]
    public int MemberId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a class.")]
    public int FitnessClassId { get; set; }
}

public sealed class BookingPageViewModel
{
    public CreateBookingViewModel Form { get; set; } = new();
    public IReadOnlyList<Member> Members { get; set; } = [];
    public IReadOnlyList<FitnessClass> ScheduledClasses { get; set; } = [];
    public IReadOnlyList<Booking> Bookings { get; set; } = [];
}

public sealed class TrainerCreateViewModel
{
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 8)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string CertificationCode { get; set; } = string.Empty;
}

public sealed class NotificationsPageViewModel
{
    public Guid LoggerInstanceId { get; set; }
    public IReadOnlyList<NotificationMessage> Notifications { get; set; } = [];
    public IReadOnlyList<LogEntry> Logs { get; set; } = [];
}
