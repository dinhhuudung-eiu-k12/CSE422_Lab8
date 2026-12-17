using FitnessCenter.Domain.Exceptions;

namespace FitnessCenter.Domain.Entities;

public sealed class Trainer : Person
{
    public string Specialization { get; private set; } = string.Empty;
    public string CertificationCode { get; private set; } = string.Empty;

    public ICollection<FitnessClass> Classes { get; private set; } = new List<FitnessClass>();

    private Trainer()
    {
    }

    public Trainer(string fullName, string email, string phoneNumber, string specialization, string certificationCode)
        : base(fullName, email, phoneNumber)
    {
        UpdateProfile(specialization, certificationCode);
    }

    public void UpdateProfile(string specialization, string certificationCode)
    {
        if (string.IsNullOrWhiteSpace(specialization))
        {
            throw new DomainValidationException("Specialization is required.");
        }

        if (string.IsNullOrWhiteSpace(certificationCode))
        {
            throw new DomainValidationException("Certification code is required.");
        }

        Specialization = specialization.Trim();
        CertificationCode = certificationCode.Trim().ToUpperInvariant();
    }
}
