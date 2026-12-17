using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class BookingsController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IMemberService _memberService;
    private readonly IFitnessClassService _classService;

    public BookingsController(
        IBookingService bookingService,
        IMemberService memberService,
        IFitnessClassService classService)
    {
        _bookingService = bookingService;
        _memberService = memberService;
        _classService = classService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await BuildPageModelAsync(new CreateBookingViewModel(), cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookingPageViewModel input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = await BuildPageModelAsync(input.Form, cancellationToken);
            return View(nameof(Index), invalidModel);
        }

        try
        {
            await _bookingService.BookClassAsync(input.Form.MemberId, input.Form.FitnessClassId, cancellationToken);
            TempData["SuccessMessage"] = "Class booked successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is BusinessRuleException or DomainValidationException)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _bookingService.CancelBookingAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Booking cancelled successfully.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<BookingPageViewModel> BuildPageModelAsync(
        CreateBookingViewModel form,
        CancellationToken cancellationToken)
    {
        var members = await _memberService.GetMembersAsync(null, cancellationToken);
        var classes = await _classService.GetAllClassesAsync(cancellationToken);
        var bookings = await _bookingService.GetAllBookingsAsync(cancellationToken);

        return new BookingPageViewModel
        {
            Form = form,
            Members = members,
            ScheduledClasses = classes.Where(c => c.Status == ClassStatus.Scheduled).ToList(),
            Bookings = bookings
        };
    }
}
