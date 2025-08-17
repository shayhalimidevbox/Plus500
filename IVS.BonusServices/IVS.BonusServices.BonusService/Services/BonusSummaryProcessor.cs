using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;

namespace IVS.BonusServices.BonusService.Services;

public interface IBonusSummaryProcessor
{
    Task<BonusSummaryResponse> GetSummaryAsync(BonusSummaryRequest request, CancellationToken token);
}

public class BonusSummaryProcessor : IBonusSummaryProcessor
{
    private readonly IBonusConfigurationService _configurationService;
    private readonly IBonusAllocationService _allocationService;
    public BonusSummaryProcessor(IBonusConfigurationService configurationService, IBonusAllocationService allocationService)
    {
        _configurationService = configurationService;
        _allocationService = allocationService;
    }

    public async Task<BonusSummaryResponse> GetSummaryAsync(BonusSummaryRequest request, CancellationToken token)
    {
        var preFirstDeposit = !request.IsFirstDepositor;
        var configs = await _configurationService.GetEligibleAsync(
            preFirstDeposit,
            request.ProductType,
            request.RegulationType, token);
        var getBonusAllocationsFilteredResult = await _allocationService.GetFilteredAsync(new GetBonusAllocationsFilteredRequest()
        {
            UserRoleId = request.UserRoleId
        }, token);
        var allocationsBundles = getBonusAllocationsFilteredResult.Records!;
        return new BonusSummaryResponse()
        {
            BonusTypesSummary = allocationsBundles
                .Where(allocationBundle => allocationBundle.BonusAllocation.Status.IsActive())
                .GroupBy(allocationBundle => allocationBundle.BonusConfigurationLog.BonusType)
                .Select(typeAllocationBundles => new BonusTypeSummary()
                {
                    ActiveBonusAmount = typeAllocationBundles.Select(allocationBundle => allocationBundle.BonusAllocation).ToActiveBonusAmount(),
                    BonusType = typeAllocationBundles.Key,
                    LastUpdateDate = typeAllocationBundles.Max(allocationBundle => allocationBundle.BonusAllocation.LastUpdateDate)
                })
                .ToList(),
            EligibleBonusTypes = configs.Select(config => config.BonusType)
                        .Distinct()
                        .ToList(),
            HasBonusHistory = allocationsBundles.Any()
        };
    }
}