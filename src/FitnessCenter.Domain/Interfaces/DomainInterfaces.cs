namespace FitnessCenter.Domain.Interfaces;

public interface IEntity
{
    int Id { get; }
    DateTime CreatedAtUtc { get; }
}

public interface ISchedulable
{
    DateTime StartTime { get; }
    DateTime EndTime { get; }
    bool OverlapsWith(ISchedulable other);
}
