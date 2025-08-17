using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.Enums;
using IVS.Logging;
using ECommissionType = IVS.FuturesTradingServices.Enums.ECommissionType;

namespace IVS.BonusServices.BonusService.Services.Futures;

public interface IFuturesCommissionHandler
{
   Task<HandleCommissionResult> HandleCommissionEventAsync(FuturesUserRoleCommissions userRoleCommissions);
}

public class FuturesCommissionHandler : IFuturesCommissionHandler
{
   private readonly IBonusAllocationService _bonusAllocationService;
   private readonly IEventsPublisher _eventsPublisher;
   private readonly IMapper _mapper;
   private readonly ILogger<FuturesCommissionHandler> _logger;
   
   public FuturesCommissionHandler(IBonusAllocationService bonusAllocationService, IEventsPublisher eventsPublisher, IMapper mapper, ILogger<FuturesCommissionHandler> logger)
   {
       _bonusAllocationService = bonusAllocationService;
       _eventsPublisher = eventsPublisher;
       _mapper = mapper;
       _logger = logger;
   }
   
   public async Task<HandleCommissionResult> HandleCommissionEventAsync(FuturesUserRoleCommissions userRoleCommissions)
   {
       using var cts = new CancellationTokenSource(10000);
       var cachedCommissionCreditAllocationBundles = await GetRelevantAllocationAsync(userRoleCommissions.UserRoleId, cts.Token);
       if (!cachedCommissionCreditAllocationBundles.Any())
       {
           return new HandleCommissionResult()
           {
               ShouldRetry = false
           };
       }
       var futuresCommission = _mapper.Map<FuturesUserRoleCommissions>(userRoleCommissions);
       var sortedCachedCommissionCreditAllocationBundles = cachedCommissionCreditAllocationBundles
           .OrderBy(bundle => bundle.BonusAllocation.ExpiryDate)
           .ToList();
       List<BonusBundleUpdateRequest> bonusBundleUpdateRequests = new List<BonusBundleUpdateRequest>();
       List<BonusAllocation> modifiedCommissionCreditAllocations = new List<BonusAllocation>();
       foreach (var cachedAllocationBundle in sortedCachedCommissionCreditAllocationBundles)
       {
           var updateRequests =
               CreateModifiedAllocationRequests(cachedAllocationBundle.BonusAllocation,
                   futuresCommission.Commissions);
           if (!updateRequests.Any())
           {
               break;
           }
           bonusBundleUpdateRequests.Add(new BonusBundleUpdateRequest
           {
               BonusAllocationBundle = cachedAllocationBundle,
               UpdateRequests = updateRequests
           });
           
           modifiedCommissionCreditAllocations.Add(updateRequests.Last().ModifiedAllocation); 
       }
       var updatedCachedCommissionCreditAllocation = 
           modifiedCommissionCreditAllocations
               .Concat(
                   sortedCachedCommissionCreditAllocationBundles
                       .Where(cachedAllocationBundle => modifiedCommissionCreditAllocations
                           .All(modifiedAllocation => modifiedAllocation.BonusAllocationId != cachedAllocationBundle.BonusAllocation.BonusAllocationId))
                       .Select(cachedAllocationBundle => cachedAllocationBundle.BonusAllocation))
               .ToList();
       
       foreach (var bonusBundleUpdateRequest in bonusBundleUpdateRequests)
       { 
           var completedUpdates = bonusBundleUpdateRequest.BonusAllocationBundle == bonusBundleUpdateRequests.Last().BonusAllocationBundle;
           var result =
               await _bonusAllocationService.UpdateAsync(bonusBundleUpdateRequest.BonusAllocationBundle.BonusAllocation, 
                   bonusBundleUpdateRequest.UpdateRequests,
                   completedUpdates,
                   cts.Token);
 
           if (completedUpdates && !result.IsSuccess)
           {
               return new HandleCommissionResult
               {
                   ShouldRetry = result.ErrorType == EBonusAllocationUpdateErrorType.ConcurrencyError
               };
           }
       }
       
       foreach (var bonusBundleUpdateRequest in bonusBundleUpdateRequests)
       {
           var lastModifiedAllocation = bonusBundleUpdateRequest.UpdateRequests.Last().ModifiedAllocation;
           var refundAmountInUserCurrency = bonusBundleUpdateRequest.BonusAllocationBundle.BonusAllocation.RemainingAmountInUserCurrency -
                                            lastModifiedAllocation.RemainingAmountInUserCurrency;
           
           await _eventsPublisher.PublishCommissionRefundAsync(lastModifiedAllocation, refundAmountInUserCurrency,
           EProductType.Futures, userRoleCommissions.TradeId, cts.Token);
           var updateBonusTypeSummary = new BonusTypeSummary()
           {
               ActiveBonusAmount = updatedCachedCommissionCreditAllocation.ToActiveBonusAmount(),
               BonusType = bonusBundleUpdateRequest.BonusAllocationBundle.BonusConfigurationLog.BonusType,
               LastUpdateDate = lastModifiedAllocation.LastUpdateDate
           };
           
           await _eventsPublisher.PublishAllocationSummaryAsync(userRoleCommissions.UserRoleId, updateBonusTypeSummary,
               cts.Token);
           if (bonusBundleUpdateRequest.BonusAllocationBundle.BonusAllocation.Status.IsActive() && !lastModifiedAllocation.Status.IsActive())
           {
               await _eventsPublisher.PublishBonusAllocationChange(lastModifiedAllocation,
                   bonusBundleUpdateRequest.BonusAllocationBundle.BonusConfigurationLog.BonusType, EProductType.Futures, cts.Token);
           }
       }

       return new HandleCommissionResult()
       {
           ShouldRetry = false
       };
   }

   private async Task<List<BonusAllocationBundle>> GetRelevantAllocationAsync(long userRoleId, CancellationToken token)
   {
       _logger.LogDebug(StructuredLog.Message("Received commission event")
           .AddUserRoleId(userRoleId));
       //only single first deposit commission credit bonus for now
       return (await _bonusAllocationService.GetFilteredAsync(new GetBonusAllocationsFilteredRequest()
       {
           BonusTypes = [EBonusType.CommissionCredit],
           Status = EBonusAllocationStatusExtensions.Active,
           UserRoleId = userRoleId
       }, token)).Records!;
   }


   private List<BonusAllocationUpdateRequest> CreateModifiedAllocationRequests(BonusAllocation cachedAllocation, FuturesCommission[] commissions)
   {
       var requests = new List<BonusAllocationUpdateRequest>();
       var utcNow = DateTime.UtcNow;
       foreach (var futuresCommission in commissions.Where(c => c.Type!= ECommissionType.AutoLiquidation))
       {
           if (futuresCommission.AmountInUserCurrency == 0)
           {
               continue;
           }
           var refundAmountInUserCurrency =
               Math.Min(futuresCommission.AmountInUserCurrency, cachedAllocation.RemainingAmountInUserCurrency);
           var modifiedAllocation = _mapper.Map<BonusAllocation>(cachedAllocation);
           modifiedAllocation.LastUpdateDate = utcNow;
           modifiedAllocation.RemainingAmountInUserCurrency -= refundAmountInUserCurrency;
           futuresCommission.AmountInUserCurrency -= refundAmountInUserCurrency;
           modifiedAllocation.Status = modifiedAllocation.RemainingAmountInUserCurrency <= 0
               ? EBonusAllocationStatus.Fulfilled
               : EBonusAllocationStatus.PartiallyUsed;
           requests.Add(new BonusAllocationUpdateRequest()
           {
               ModifiedAllocation = modifiedAllocation,
               TriggerId = futuresCommission.CommissionId
           });
           if (modifiedAllocation.Status == EBonusAllocationStatus.Fulfilled)
           {
               break;
           }
           cachedAllocation = modifiedAllocation;
       }
       return requests;
   }
}

public class BonusBundleUpdateRequest
{
    public BonusAllocationBundle BonusAllocationBundle { get; set; } 
    public List<BonusAllocationUpdateRequest> UpdateRequests { get; set; } = new List<BonusAllocationUpdateRequest>();
}


public class HandleCommissionResult
{
   public bool ShouldRetry { get; set; }
}


















