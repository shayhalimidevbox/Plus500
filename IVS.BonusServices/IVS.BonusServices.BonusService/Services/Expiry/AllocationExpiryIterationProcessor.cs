using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.Enums;
using IVS.Logging;
using BonusAllocation = IVS.BonusServices.BonusService.Model.Allocation.BonusAllocation;

namespace IVS.BonusServices.BonusService.Services.Expiry;

public interface IAllocationExpiryIterationProcessor
{
    Task ExecuteAsync(string taskId, TimeSpan interval, CancellationToken token);
    Task UpdateExpiredAllocationsAsync(CancellationToken token);
}

public class AllocationExpiryIterationProcessor : IAllocationExpiryIterationProcessor
{
    private readonly IBonusAllocationService _bonusAllocationService;
    private readonly ITaskRunRegistry _taskRunRegistry;
    private readonly IMapper _mapper;
    private readonly IEventsPublisher _eventsPublisher;
    private readonly INotificationProcessor _notificationProcessor;
    private readonly ILogger<AllocationExpiryIterationProcessor> _logger;

    public AllocationExpiryIterationProcessor(IBonusAllocationService bonusAllocationService,
        ITaskRunRegistry taskRunRegistry, ILogger<AllocationExpiryIterationProcessor> logger, IMapper mapper, IEventsPublisher eventsPublisher, INotificationProcessor notificationProcessor)
    {
        _bonusAllocationService = bonusAllocationService;
        _taskRunRegistry = taskRunRegistry;
        _logger = logger;
        _mapper = mapper;
        _eventsPublisher = eventsPublisher;
        _notificationProcessor = notificationProcessor;
    }

    public async Task ExecuteAsync(string taskId, TimeSpan interval, CancellationToken token)
    {
        if (!await _taskRunRegistry.TryRegisterForTaskRunAsync(taskId, interval, token))
        {
            return;
        }
        await UpdateExpiredAllocationsAsync(token);
    }

    public async Task UpdateExpiredAllocationsAsync(CancellationToken token)
    {
        var getFilteredResult = await _bonusAllocationService.GetFilteredAsync(
            new GetBonusAllocationsFilteredRequest()
            {
                Status = EBonusAllocationStatusExtensions.Active
            }, token);
        var userRoleAllocationBundles = getFilteredResult.Records!
            .ToLookup(bundle => bundle.BonusAllocation.UserRoleId);
        foreach (var userRoleBundles in userRoleAllocationBundles)
        {
            foreach (var bundlesByBonusType in userRoleBundles.ToLookup(bundle => bundle.BonusConfigurationLog.BonusType))
            {
                await UpdateExpiredAllocationBonusTypeAsync(userRoleBundles.Key, bundlesByBonusType.Key, bundlesByBonusType, token);

            }
        }
    }

    private async Task UpdateExpiredAllocationBonusTypeAsync(long userRoleId, EBonusType bonusType, IEnumerable<BonusAllocationBundle> bundles, CancellationToken token)
    {
        var utcNow = DateTime.UtcNow;
        var activeAllocations = new List<BonusAllocation>();
        bool userAllocationsChanged = false;
        foreach (var bonusAllocationBundle in bundles)
        {
            if (bonusAllocationBundle.BonusAllocation.ExpiryDate > utcNow)
            {
                activeAllocations.Add(bonusAllocationBundle.BonusAllocation);
                continue;
            }
            var modifiedAllocation = _mapper.Map<BonusAllocation>(bonusAllocationBundle.BonusAllocation);
            modifiedAllocation.Status = EBonusAllocationStatus.Expired;
            modifiedAllocation.LastUpdateDate = DateTime.UtcNow;
            var result = await _bonusAllocationService.UpdateAsync(bonusAllocationBundle.BonusAllocation, new List<BonusAllocationUpdateRequest>
            {
                new ()
                {
                    ModifiedAllocation = modifiedAllocation
                }
            }, completeUpdate:true, token);
            if (!result.IsSuccess)
            {
                _logger.Warn(StructuredLog.Message($"failed bonus allocation move to expired, error {result.ErrorType}")
                    .AddUserRoleId(modifiedAllocation.UserRoleId)
                    .AddLogPart(StructuredLogKey.ID, modifiedAllocation.BonusAllocationId));
                activeAllocations.Add(bonusAllocationBundle.BonusAllocation);
                continue;
            }
            userAllocationsChanged = true;
            await _notificationProcessor.SendBonusExpiryNotificationAsync(modifiedAllocation, bonusAllocationBundle.BonusConfigurationLog.EventType, token);
            await _eventsPublisher.PublishBonusAllocationChange(
                modifiedAllocation,
                bonusAllocationBundle.BonusConfigurationLog.BonusType,
                EProductType.Futures,
                token);
        }

        if (userAllocationsChanged)
        {
            var summary = new BonusTypeSummary()
            {
                ActiveBonusAmount = activeAllocations.ToActiveBonusAmount(),
                BonusType = bonusType,
                LastUpdateDate = utcNow
            };
            await _eventsPublisher.PublishAllocationSummaryAsync(userRoleId, summary, token);
        }
    }
}