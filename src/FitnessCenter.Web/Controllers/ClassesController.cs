using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class ClassesController : Controller
{
    private readonly IFitnessClassService _classService;
    private readonly ITrainerService _trainerService;

    public ClassesController(IFitnessClassService classService, ITrainerService trainerService)
    {
        _classService = classService;
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index(int? trainerId, DateTime? date, CancellationToken cancellationToken)
    {
        IReadOnlyList<Trainer> trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);
        IReadOnlyList<FitnessClass> classes = trainerId.HasValue || date.HasValue
            ? await _classService.FilterClassesAsync(trainerId, date, cancellationToken)
            : await _classService.GetAllClassesAsync(cancellationToken);

        var model = new ClassListViewModel
        {
            SelectedTrainerId = trainerId,
            SelectedDate = date,
            Trainers = trainers,
            Classes = classes
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewBag.Trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);
        return View(new FitnessClassFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FitnessClassFormViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _classService.CreateClassAsync(
                model.ClassCode,
                model.Title,
                model.TrainerId,
                model.StartTime,
                model.EndTime,
                model.Capacity,
                cancellationToken);

            TempData["SuccessMessage"] = $"Class '{model.Title}' created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is DomainValidationException or BusinessRuleException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        FitnessClass? fitnessClass = await _classService.GetByIdAsync(id, cancellationToken);
        if (fitnessClass is null)
        {
            return NotFound();
        }

        ViewBag.Trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);
        var model = new FitnessClassFormViewModel
        {
            Id = fitnessClass.Id,
            ClassCode = fitnessClass.ClassCode,
            Title = fitnessClass.Title,
            TrainerId = fitnessClass.TrainerId,
            StartTime = fitnessClass.StartTime,
            EndTime = fitnessClass.EndTime,
            Capacity = fitnessClass.Capacity
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FitnessClassFormViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _classService.UpdateClassAsync(
                model.Id,
                model.ClassCode,
                model.Title,
                model.TrainerId,
                model.StartTime,
                model.EndTime,
                model.Capacity,
                cancellationToken);

            TempData["SuccessMessage"] = $"Class '{model.Title}' updated and booked members were notified.";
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
    public async Task<IActionResult> Cancel(int id, string? reason, CancellationToken cancellationToken)
    {
        try
        {
            await _classService.CancelClassAsync(id, reason ?? "Cancelled by staff", cancellationToken);
            TempData["SuccessMessage"] = "Class cancelled. Booked members were notified via Email, SMS, and Push, and their plan limit was restored.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _classService.DeleteClassAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Class deleted successfully.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
