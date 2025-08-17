using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Services;

public interface IBonusConfigurationRequestValidator
{
    Task<(bool, string?)> IsValidRequestAsync(BonusConfigurationValidationParams request, CancellationToken token);
}

public class BonusConfigurationRequestValidator : IBonusConfigurationRequestValidator
{
    private readonly IBonusConfigurationRepository _bonusConfigurationRepository;

    public BonusConfigurationRequestValidator(IBonusConfigurationRepository bonusConfigurationRepository)
    {
        _bonusConfigurationRepository = bonusConfigurationRepository;
    }

    public async Task<(bool, string?)> IsValidRequestAsync(BonusConfigurationValidationParams request, CancellationToken token)
    {
        var name = request.Name;
        var productType = request.ProductType;
        var regulationType = request.RegulationType;
        var bonusAmountInUsd = request.BonusAmountInUsd;
        var maxAllocationAmountInUsd = request.MaxAllocationAmountInUsd;
        var bonusType = request.BonusType;
        var eventType = request.EventType;
        var maxBonusCountPerUser = request.MaxBonusCountPerUser;
        var minDepositAmountInUsd = request.MinDepositAmountInUsd;
        var supportAgentMaxPercentage = request.SupportAgentMaxPercentage;
        var supportManagerMaxPercentage = request.SupportManagerMaxPercentage;
        var timeToLiveDays = request.TimeToLiveDays;

        if (request.BonusCode != null)
        {
            // Get all configurations with the same bonus code
            var existingConfigurations = await _bonusConfigurationRepository.GetFilteredAsync(
                new GetBonusConfigurationsFilteredRequest
                {
                    BonusCode = request.BonusCode
                }, token);
            
            if (existingConfigurations.Any())
            {
                return (false, $"Bonus code '{request.BonusCode}' already exists in another configuration");
            }
        }
        
        if (string.IsNullOrEmpty(name))
        {
            return (false, $"{nameof(name)} must contains value");
        }
        if (productType != EProductType.Futures)
        {
            return (false, $"{nameof(productType)}: {productType} not supported");
        }
        if (regulationType != ERegulationType.CFTC)
        {
            return (false, $"{regulationType}: {regulationType} not supported");
        }
        if (maxAllocationAmountInUsd < 0)
        {
            return (false, $"{nameof(maxAllocationAmountInUsd)}: {maxAllocationAmountInUsd} cant be negative");
        }
        if (bonusAmountInUsd <= 0)
        {
            return (false, $"{nameof(bonusAmountInUsd)}: {bonusAmountInUsd} must be positive");
        }
        if (!bonusType.IsContainingEvent(eventType))
        {
            return (false, $"Bonus Type ,{bonusType}, is not valid for the selected Event Type, {eventType}");
        }
        if (maxBonusCountPerUser < 1)
        {
            return (false, $"{nameof(maxBonusCountPerUser)}: {maxBonusCountPerUser} cant be less than one");
        }

        if (bonusType == EBonusType.CommissionCredit)
        {
            if (eventType == EBonusEventType.InitialDeposit)
            {
                if (minDepositAmountInUsd == null)
                {
                    return (false, $"{nameof(minDepositAmountInUsd)} is mandatory with {EBonusEventType.InitialDeposit} event");
                }
                if (minDepositAmountInUsd < 0)
                {
                    return (false, $"{nameof(minDepositAmountInUsd)}: {minDepositAmountInUsd} cant be negative");
                }
                if (maxAllocationAmountInUsd == null)
                {
                    return (false, $"{nameof(maxAllocationAmountInUsd)} is mandatory with {EBonusEventType.InitialDeposit} event");
                }
                if (maxAllocationAmountInUsd < 0)
                {
                    return (false, $"{nameof(maxAllocationAmountInUsd)}: {maxAllocationAmountInUsd} cant be negative");
                }
                if (maxBonusCountPerUser != null)
                {
                    return (false, $"{nameof(maxBonusCountPerUser)} is not a valid field under {EBonusEventType.InitialDeposit} event");
                }
            }
            else
            {
                if (minDepositAmountInUsd != null)
                {
                    return (false, $"{nameof(minDepositAmountInUsd)}: {minDepositAmountInUsd} must be null with {eventType} event");
                }

                if (maxAllocationAmountInUsd != null)
                {
                    return (false, $"{nameof(maxAllocationAmountInUsd)}: {maxAllocationAmountInUsd} must be null with {eventType} event");
                }
            }

            if (eventType.IsOngoingBonusMechanism())
            {
                if (supportAgentMaxPercentage is < 0 or > 100)
                {
                    return (false, $"{nameof(supportAgentMaxPercentage)}: {supportAgentMaxPercentage} must be between 0 and 100");
                }
                if (supportManagerMaxPercentage is < 0 or > 100)
                {
                    return (false, $"{nameof(supportManagerMaxPercentage)}: {supportManagerMaxPercentage} must be between 0 and 100");
                }
                if (timeToLiveDays is < 1 or > 365 )
                {
                    return (false, $"{nameof(timeToLiveDays)}: {timeToLiveDays} must be between 1 and 365");
                }
            } 
            else
            {
                if (supportAgentMaxPercentage != null)
                {
                    return (false, $"{nameof(supportAgentMaxPercentage)}: {supportAgentMaxPercentage} must be null with {eventType} event");
                }
                if (supportManagerMaxPercentage != null)
                {
                    return (false, $"{nameof(supportManagerMaxPercentage)}: {supportManagerMaxPercentage} must be null with {eventType} event");
                }
            }
        }
        else if (bonusType == EBonusType.Cash)
        {
            if (bonusAmountInUsd > 1000)
            {
                return (false, $"{nameof(bonusAmountInUsd)}: {bonusAmountInUsd} must be less than or equal to 1000$ with {eventType} event");
            }

            if (maxBonusCountPerUser > 2)
            {
                return (false, $"{nameof(maxBonusCountPerUser)}: {maxBonusCountPerUser} must be less than or equal to 2 with {eventType} event");
            }
        }

        return (true, null);
    }
}

public class BonusConfigurationValidationParams
{
    public EBonusEventType EventType { get; set; }
    public EBonusType BonusType { get; set; }
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public decimal? MinDepositAmountInUsd { get; set; }
    public decimal BonusAmountInUsd { get; set; }
    public uint? TimeToLiveDays { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; }
    public uint? MaxBonusCountPerUser { get; set; }
    public decimal? SupportAgentMaxPercentage { get; set; }
    public decimal? SupportManagerMaxPercentage { get; set; }
    public ERegulationType RegulationType { get; set; }
    public EProductType ProductType { get; set; }
    public string? BonusCode { get; set; }
}