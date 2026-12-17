using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Application.Services;

public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IRepository<Payment> _paymentRepository;
    private readonly IFeeCalculationService _feeCalculationService;
    private readonly IFitnessCenterLogger _logger;

    public MemberService(
        IMemberRepository memberRepository,
        IRepository<Payment> paymentRepository,
        IFeeCalculationService feeCalculationService,
        IFitnessCenterLogger logger)
    {
        _memberRepository = memberRepository;
        _paymentRepository = paymentRepository;
        _feeCalculationService = feeCalculationService;
        _logger = logger;
    }

    public Task<IReadOnlyList<Member>> GetMembersAsync(string? searchQuery = null, CancellationToken cancellationToken = default)
    {
        return _memberRepository.SearchAsync(searchQuery, cancellationToken);
    }

    public Task<Member?> GetMemberByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _memberRepository.GetWithDetailsAsync(id, cancellationToken);
    }

    public async Task<Member> CreateMemberAsync(
        string memberCode,
        string fullName,
        string email,
        string phoneNumber,
        PlanType planType,
        DateTime startDate,
        int durationMonths,
        string? discountStrategyName = null,
        CancellationToken cancellationToken = default)
    {
        string normalizedCode = memberCode.Trim().ToUpperInvariant();
        if (await _memberRepository.MemberCodeExistsAsync(normalizedCode, null, cancellationToken))
        {
            throw new BusinessRuleException($"Member code '{normalizedCode}' already exists.");
        }

        FeeBreakdown breakdown = _feeCalculationService.CalculateFee(planType, durationMonths, discountStrategyName);

        var member = new Member(
            normalizedCode,
            fullName,
            email,
            phoneNumber,
            planType,
            startDate,
            durationMonths,
            isActive: true);

        await _memberRepository.AddAsync(member, cancellationToken);
        await _memberRepository.SaveChangesAsync(cancellationToken);

        var payment = new Payment(
            member.Id,
            planType,
            durationMonths,
            breakdown.BaseAmount,
            breakdown.DiscountAmount,
            breakdown.FinalAmount,
            breakdown.AppliedRule);

        await _paymentRepository.AddAsync(payment, cancellationToken);
        await _paymentRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInfo(
            "MemberService",
            $"Created member {member.MemberCode} ({member.FullName}) on {planType} plan for {durationMonths} month(s). Fee: {breakdown.FinalAmount:N0} VND ({breakdown.AppliedRule}).");

        return member;
    }

    public async Task UpdateMemberAsync(
        int id,
        string memberCode,
        string fullName,
        string email,
        string phoneNumber,
        PlanType planType,
        DateTime startDate,
        DateTime endDate,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        Member member = await _memberRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessRuleException($"Member with ID {id} was not found.");

        string normalizedCode = memberCode.Trim().ToUpperInvariant();
        if (await _memberRepository.MemberCodeExistsAsync(normalizedCode, id, cancellationToken))
        {
            throw new BusinessRuleException($"Member code '{normalizedCode}' is already used by another member.");
        }

        member.SetMemberCode(normalizedCode);
        member.UpdateContactInfo(fullName, email, phoneNumber);
        member.UpdateMembershipDates(planType, startDate, endDate, isActive);

        await _memberRepository.UpdateAsync(member, cancellationToken);
        await _memberRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInfo("MemberService", $"Updated member {member.MemberCode} ({member.FullName}).");
    }

    public async Task DeleteMemberAsync(int id, CancellationToken cancellationToken = default)
    {
        Member member = await _memberRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessRuleException($"Member with ID {id} was not found.");

        await _memberRepository.DeleteAsync(member, cancellationToken);
        await _memberRepository.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("MemberService", $"Deleted member {member.MemberCode} ({member.FullName}).");
    }
}
