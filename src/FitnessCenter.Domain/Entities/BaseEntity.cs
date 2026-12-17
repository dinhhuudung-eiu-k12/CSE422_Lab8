using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Domain.Interfaces;

namespace FitnessCenter.Domain.Entities;

public abstract class BaseEntity : IEntity
{
    public int Id { get; protected set; }
    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
}

public abstract class Person : BaseEntity
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;

    protected Person()
    {
    }

    protected Person(string fullName, string email, string phoneNumber)
    {
        UpdateContactInfo(fullName, email, phoneNumber);
    }

    public void UpdateContactInfo(string fullName, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainValidationException("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new DomainValidationException("A valid email address is required.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Trim().Length < 8)
        {
            throw new DomainValidationException("A valid phone number with at least 8 characters is required.");
        }

        FullName = fullName.Trim();
        Email = email.Trim();
        PhoneNumber = phoneNumber.Trim();
    }
}
