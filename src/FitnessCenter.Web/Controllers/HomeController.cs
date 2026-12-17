using System.Diagnostics;
using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Records;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IFitnessClassService _classService;
    private readonly IBookingService _bookingService;
    private readonly IFeeCalculationService _feeCalculationService;
    private readonly INotificationLogStore _notificationStore;

    public HomeController(
        IMemberService memberService,
        IFitnessClassService classService,
        IBookingService bookingService,
        IFeeCalculationService feeCalculationService,
        INotificationLogStore notificationStore)
    {
        _memberService = memberService;
        _classService = classService;
        _bookingService = bookingService;
        _feeCalculationService = feeCalculationService;
        _notificationStore = notificationStore;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var members = await _memberService.GetMembersAsync(null, cancellationToken);
        var classes = await _classService.GetAllClassesAsync(cancellationToken);
        var bookings = await _bookingService.GetAllBookingsAsync(cancellationToken);

        var model = new DashboardViewModel
        {
            TotalMembers = members.Count,
            ActiveMembers = members.Count(m => m.IsMembershipActiveOn(DateTime.Today)),
            ScheduledClasses = classes.Count(c => c.Status == ClassStatus.Scheduled),
            ConfirmedBookings = bookings.Count(b => b.Status == BookingStatus.Confirmed),
            UpcomingClasses = classes.Where(c => c.Status == ClassStatus.Scheduled).Take(5).ToList(),
            RecentNotifications = _notificationStore.GetRecent(6)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult CalculateFee(PlanType planType, int durationMonths, string? strategy)
    {
        if (durationMonths <= 0)
        {
            return BadRequest(new { error = "Duration must be at least 1 month." });
        }

        FeeBreakdown breakdown = _feeCalculationService.CalculateFee(planType, durationMonths, strategy);
        return Json(breakdown);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
