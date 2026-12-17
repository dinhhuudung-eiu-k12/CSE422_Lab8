using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenter.Web.Controllers;

public sealed class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var trainers = await _trainerService.GetAllTrainersAsync(cancellationToken);
        return View(trainers);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TrainerCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TrainerCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _trainerService.CreateTrainerAsync(
                model.FullName,
                model.Email,
                model.PhoneNumber,
                model.Specialization,
                model.CertificationCode,
                cancellationToken);

            TempData["SuccessMessage"] = $"Trainer '{model.FullName}' added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }
}

public sealed class NotificationsController : Controller
{
    private readonly INotificationLogStore _notificationStore;
    private readonly IFitnessCenterLogger _logger;

    public NotificationsController(INotificationLogStore notificationStore, IFitnessCenterLogger logger)
    {
        _notificationStore = notificationStore;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var model = new NotificationsPageViewModel
        {
            LoggerInstanceId = _logger.InstanceId,
            Notifications = _notificationStore.GetRecent(100),
            Logs = _logger.GetRecentLogs(100)
        };

        return View(model);
    }
}
