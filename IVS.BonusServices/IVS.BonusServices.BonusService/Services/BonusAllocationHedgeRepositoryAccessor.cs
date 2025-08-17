using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;

namespace IVS.BonusServices.BonusService.Services;

public class BonusAllocationHedgeRepositoryAccessor : IBonusAllocationHedgeRepositoryAccessor
{
    private readonly IServiceScopeFactory _scopeFactory;

    public BonusAllocationHedgeRepositoryAccessor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }
    public async Task<List<BonusConfiguration>> BonusConfigurationsAsync(GetBonusConfigurationsFilteredRequest getBonusConfigurationsFilteredRequest,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IBonusConfigurationRepository>().GetFilteredAsync(getBonusConfigurationsFilteredRequest,cancellationToken);
    }

    public async Task<List<BonusAllocationBundle>> GetAllocationsAsync(GetBonusAllocationsFilteredRequest getBonusAllocationsFilteredRequest,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var getFilteredResult = await scope.ServiceProvider
            .GetRequiredService<IBonusAllocationRepository>()
            .GetFilteredAsync(getBonusAllocationsFilteredRequest, cancellationToken);
        return getFilteredResult.Records!;
    }

    public async Task<BonusConfiguration?> GetConfigurationAsync(long bonusConfigurationId, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IBonusConfigurationRepository>().GetByIdAsync(bonusConfigurationId, cancellationToken);
    }
}

public interface IBonusAllocationHedgeRepositoryAccessor
{
    public Task<List<BonusConfiguration>> BonusConfigurationsAsync(GetBonusConfigurationsFilteredRequest getBonusConfigurationsFilteredRequest, CancellationToken cancellationToken);
    Task<List<BonusAllocationBundle>> GetAllocationsAsync(GetBonusAllocationsFilteredRequest getBonusAllocationsFilteredRequest, CancellationToken cancellationToken);
    Task<BonusConfiguration?> GetConfigurationAsync(long bonusConfigurationId, CancellationToken cancellationToken);
}