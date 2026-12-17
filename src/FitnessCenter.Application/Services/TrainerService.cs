using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;

namespace FitnessCenter.Application.Services;

public sealed class TrainerService : ITrainerService
{
    private readonly IRepository<Trainer> _trainerRepository;
    private readonly IFitnessCenterLogger _logger;

    public TrainerService(IRepository<Trainer> trainerRepository, IFitnessCenterLogger logger)
    {
        _trainerRepository = trainerRepository;
        _logger = logger;
    }

    public Task<IReadOnlyList<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
    {
        return _trainerRepository.GetAllAsync(cancellationToken);
    }

    public Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _trainerRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Trainer> CreateTrainerAsync(
        string fullName,
        string email,
        string phoneNumber,
        string specialization,
        string certificationCode,
        CancellationToken cancellationToken = default)
    {
        var trainer = new Trainer(fullName, email, phoneNumber, specialization, certificationCode);
        await _trainerRepository.AddAsync(trainer, cancellationToken);
        await _trainerRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInfo("TrainerService", $"Added trainer {trainer.FullName} ({trainer.Specialization}).");
        return trainer;
    }
}
