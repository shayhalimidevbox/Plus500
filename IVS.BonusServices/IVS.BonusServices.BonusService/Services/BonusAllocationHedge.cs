using IVS.BonusServices.BonusService.Calculations;
using IVS.BonusServices.BonusService.Client.ClientApi;
using IVS.BonusServices.BonusService.Client.ClientApi.Events;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services.Cache;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Consumer;
using IVS.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace IVS.BonusServices.BonusService.Services
{
    public class BonusAllocationHedge : BaseEventsConsumer, IBonusAllocationHedge
    {
        private readonly ILogger<BonusAllocationHedge> _logger;
        private readonly IOptions<ServiceIdentityOptions> _serviceIdentityOptions;
        private readonly ConcurrentDictionary<int, AllocationHedgeMonthCache>  _allocationHedgeMonthCache;
        private readonly IBonusAllocationHedgeRepositoryAccessor _bonusAllocationHedgeRepositoryAccessor;

        public BonusAllocationHedge(IRabbitClient rabbitClient, IBonusAllocationHedgeRepositoryAccessor bonusAllocationHedgeRepositoryAccessor,
            ILogger<BonusAllocationHedge> logger, IOptions<ServiceIdentityOptions> serviceIdentityOptions) : base(rabbitClient, logger)
        {
            _bonusAllocationHedgeRepositoryAccessor = bonusAllocationHedgeRepositoryAccessor;
            _logger = logger;
            _serviceIdentityOptions = serviceIdentityOptions;
            _allocationHedgeMonthCache = new ConcurrentDictionary<int, AllocationHedgeMonthCache>();
        }

        public AllocationHedgeMonthCache GetCurrentAllocationHedge()
        {
            return GetAllocationHedge(DateTime.UtcNow);
        }

        public void ResetHedgeAllocationsAsync()
        {
            _allocationHedgeMonthCache.Clear();
        }

        private AllocationHedgeMonthCache GetAllocationHedge(DateTime byDate)
        {
            return _allocationHedgeMonthCache.GetOrAdd(byDate.Month, i => new AllocationHedgeMonthCache());
        }

        protected override ERabbitCluster RabbitCluster => ERabbitCluster.Default;
        protected override void ConsumerOptionsCustomizer(RabbitConsumerOptions options)
        {
            options.ExchangeName = BonusServiceEventsClient.ExchangeName;
            options.QueueName = BonusServiceEventsClient.ExchangeName + _serviceIdentityOptions.Value.IdentityName;
            options.MaximumMessagesLimit = 10000;
            options.AutoDeleteQueue = true;
            options.ConcurrencyProcessing = 5;
            options.PrefetchCount = 20;
        }

        internal override async Task InitAsync(CancellationToken cancellationToken)
        {
            var activeBonusConfigurations = await _bonusAllocationHedgeRepositoryAccessor.BonusConfigurationsAsync(
                new GetBonusConfigurationsFilteredRequest(),
            cancellationToken);

            activeBonusConfigurations.ForEach(bonusConfiguration =>
                GetCurrentAllocationHedge().BonusAllocationsPerBonusType[bonusConfiguration.BonusType][bonusConfiguration.BonusConfigurationId] =
                    new BonusConfigurationAllocations
                    {
                        MaxAllocationAmountInUsd = bonusConfiguration.MaxAllocationAmountInUsd
                    });

            foreach (var bonusAllocationsPerBonusType in GetCurrentAllocationHedge().BonusAllocationsPerBonusType)
            {
                var liveAllocations = await _bonusAllocationHedgeRepositoryAccessor.GetAllocationsAsync(new GetBonusAllocationsFilteredRequest
                {   
                    BonusTypes = [bonusAllocationsPerBonusType.Key],
                    Status = EBonusAllocationStatusExtensions.Active,
                    MinCreationDate = DateTime.UtcNow.ToStartOfMonthDate()
                }, cancellationToken);
                foreach (var liveAllocationsPerBonusConfigurationId in liveAllocations.GroupBy(ba =>
                             ba.BonusAllocation.BonusConfigurationId))
                {
                    bonusAllocationsPerBonusType.Value[liveAllocationsPerBonusConfigurationId.Key]
                            .AllocatedAmountInUsd =
                        liveAllocationsPerBonusConfigurationId.Sum(ba =>
                            CalculationUtils.ConvertCurrency(ba.BonusAllocation.BonusAmountInUserCurrency, "USD",
                                "USD"));
                }
            }
        }

        protected override void SubscribeConsumers()
        {
            SubscribeConsumer<BonusAllocationUpdateEvent>(HandleBonusAllocationUpdateEventAsync);
            SubscribeConsumer<BonusConfigurationUpdateEvent>(HandleBonusConfigurationUpdateEventAsync);
        }

        private Task<EDeliveryResult> HandleBonusConfigurationUpdateEventAsync(BonusConfigurationUpdateEvent arg1, DeliveredMessageArgs arg2)
        {
            var configAllocations = GetAllocationHedge(DateTime.UtcNow).BonusAllocationsPerBonusType.Values
                .SelectMany(x => x);
            foreach (var configAllocation in configAllocations)
            {
                if (configAllocation.Key != arg1.BonusConfigurationId)
                {
                    continue;
                }
                configAllocation.Value.MaxAllocationAmountInUsd = arg1.MaxAllocationAmountInUsd;
            }

            
            return Task.FromResult(EDeliveryResult.Ack);
        }

        internal Task<EDeliveryResult> HandleBonusAllocationUpdateEventAsync(BonusAllocationUpdateEvent e,
            DeliveredMessageArgs arg2)
        {
            _logger.LogInformation(new StructuredLog("Handle allocation update event")
                .AddLogPart(StructuredLogKey.ID, e.AllocationId).AddUserRoleId(e.UserRoleId));
            if (e.AllocationCreationDate < DateTime.UtcNow.ToStartOfMonthDate())
            {
                //if this bonus allocation happen in previous month ignore for now
                return Task.FromResult(EDeliveryResult.Ack);
            }
            
            if (e.IsAllocated)
            {
                GetAllocationHedge(e.AllocationCreationDate).BonusAllocationsPerBonusType[e.BonusType].AddOrUpdate(e.BonusConfigurationId,  _ => GetConfigurationAllocationsFromDbAsync(e).Result,
                    (_, current) => new BonusConfigurationAllocations
                    {
                        AllocatedAmountInUsd = current.AllocatedAmountInUsd + e.BonusAmount,
                        MaxAllocationAmountInUsd = current.MaxAllocationAmountInUsd
                    });
            }
            else
            {
                GetAllocationHedge(e.AllocationCreationDate).BonusAllocationsPerBonusType[e.BonusType].AddOrUpdate(e.BonusConfigurationId,  _ =>
                    {
                        _logger.Warn(new StructuredLog("Got an un allocation event but memory has no allocations")
                            .AddLogPart(StructuredLogKey.ID, e.AllocationId).AddUserRoleId(e.UserRoleId));
                        return GetConfigurationAllocationsFromDbAsync(e).Result;
                    },
                    (_, current) => new BonusConfigurationAllocations
                    {
                        MaxAllocationAmountInUsd = current.MaxAllocationAmountInUsd,
                        AllocatedAmountInUsd = current.AllocatedAmountInUsd - e.BonusAmount
                    });
            }

            return Task.FromResult(EDeliveryResult.Ack);
        }

        private async Task<BonusConfigurationAllocations> GetConfigurationAllocationsFromDbAsync(BonusAllocationUpdateEvent e)
        {
            using var cancellationTokenSource = new CancellationTokenSource(3000);

            var activeBonusConfiguration = await _bonusAllocationHedgeRepositoryAccessor.GetConfigurationAsync(e.BonusConfigurationId, cancellationTokenSource.Token);

            if (activeBonusConfiguration == null)
            {
                _logger.LogError(new StructuredLog("Missing bonus configuration")
                    .AddLogPart(StructuredLogKey.ID, e.BonusConfigurationId)
                    .AddLogPart(StructuredLogKey.Action, $"Bonus allocation id = {e.AllocationId}")
                    .AddUserRoleId(e.UserRoleId));
                throw new ArgumentException("Missing bonus configuration");
            }

            var liveAllocations = await _bonusAllocationHedgeRepositoryAccessor.GetAllocationsAsync(
                new GetBonusAllocationsFilteredRequest
                {
                    BonusConfigurationId = e.BonusConfigurationId,
                    Status = EBonusAllocationStatusExtensions.Active,
                    MinCreationDate = e.AllocationCreationDate.ToStartOfMonthDate(),
                }, cancellationTokenSource.Token);

            return new BonusConfigurationAllocations
            {
                MaxAllocationAmountInUsd = activeBonusConfiguration.MaxAllocationAmountInUsd,
                AllocatedAmountInUsd = liveAllocations.Sum(ba => CalculationUtils.ConvertCurrency(ba.BonusAllocation.BonusAmountInUserCurrency, "USD",
                    "USD"))
            };
        }

        public bool CanAllocateBonus(EBonusType bonusType, long bonusConfigurationId, decimal amount)
        {
            if (!GetCurrentAllocationHedge().BonusAllocationsPerBonusType.TryGetValue(bonusType, out var bonusAllocationsForBonusType)
                || !bonusAllocationsForBonusType.TryGetValue(bonusConfigurationId, out var bonusConfigurationAllocation))
            {
                _logger.LogError(new StructuredLog("Missing bonus configuration")
                    .AddLogPart(StructuredLogKey.ID, bonusConfigurationId)
                    .AddLogPart(StructuredLogKey.TYPE, bonusType.ToString()));
                return true;
            }

            if (bonusConfigurationAllocation.MaxAllocationAmountInUsd == null)
            {
                return true;
            }

            return bonusConfigurationAllocation.AllocatedAmountInUsd + amount <=
                   bonusConfigurationAllocation.MaxAllocationAmountInUsd;
        }
    }

    public interface IBonusAllocationHedge : IHostedService
    {
        bool CanAllocateBonus(EBonusType bonusType, long bonusConfigurationId, decimal amount);
        AllocationHedgeMonthCache GetCurrentAllocationHedge();
        void ResetHedgeAllocationsAsync();
    }
}
