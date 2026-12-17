using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class MembersController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IFeeCalculationService _feeCalculationService;

    public MembersController(IMemberService memberService, IFeeCalculationService feeCalculationService)
    {
        _memberService = memberService;
        _feeCalculationService = feeCalculationService;
    }

    public async Task<IActionResult> Index(string? search, CancellationToken cancellationToken)
    {
        ViewData["Search"] = search;
        IReadOnlyList<Member> members = await _memberService.GetMembersAsync(search, cancellationToken);
        return View(members);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        Member? member = await _memberService.GetMemberByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return NotFound();
        }

        return View(member);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Strategies = _feeCalculationService.GetAvailableStrategyNames();
        return View(new MemberCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberCreateViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Strategies = _feeCalculationService.GetAvailableStrategyNames();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _memberService.CreateMemberAsync(
                model.MemberCode,
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.PlanType,
                model.StartDate,
                model.DurationMonths,
                model.DiscountStrategyName,
                cancellationToken);

            TempData["SuccessMessage"] = $"Member '{model.FullName}' created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DomainValidationException or BusinessRuleException or ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        Member? member = await _memberService.GetMemberByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return NotFound();
        }

        var model = new MemberEditViewModel
        {
            Id = member.Id,
            MemberCode = member.MemberCode,
            FullName = member.FullName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            PlanType = member.PlanType,
            StartDate = member.MembershipStartDate,
            EndDate = member.MembershipEndDate,
            IsActive = member.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MemberEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _memberService.UpdateMemberAsync(
                model.Id,
                model.MemberCode,
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.PlanType,
                model.StartDate,
                model.EndDate,
                model.IsActive,
                cancellationToken);

            TempData["SuccessMessage"] = $"Member '{model.FullName}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DomainValidationException or BusinessRuleException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _memberService.DeleteMemberAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Member deleted successfully.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
