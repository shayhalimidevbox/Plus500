using System;
using System.Net.Http;
using Refit;
using System.Threading.Tasks;
using System.Threading;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.FuturesTradingServices.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public interface IBonusAllocationClientRefit
{
    [Post("/BonusAllocation/GetSummary")]
    Task<BonusSummaryResultApi> GetSummaryAsync([Body] BonusSummaryRequestApi requestApi,
        CancellationToken token);

    [Post("/BonusAllocation/GetAllocations")]
    Task<BonusAllocationResultApi> GetAllocationsAsync([Body] BonusAllocationRequestApi requestApi,
        CancellationToken token);
    
    [Post("/BonusAllocation/GetAllocationsSnapshot")]
    Task<BonusAllocationResultApi> GetAllocationsSnapshotAsync([Body] BonusAllocationSnapshotRequestApi requestApi,
        CancellationToken token);
    
    [Post("/BonusAllocation/GetAllocationsTotalAllocatedAmountByFilter")]
    Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalAllocatedAmountByFilterAsync([Body] GetAllocationsTotalAllocatedAmountByFilterRequestApi requestApi, CancellationToken token);

    [Post("/BonusAllocation/GetAllocationsTotalRemainingAmountByFilter")]
    Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalRemainingAmountByFilterAsync([Body] GetAllocationsTotalRemainingAmountByFilterRequestApi requestApi, CancellationToken token);

    [Post("/BonusAllocation/GetAllocationsLog")]
    Task<GetBonusAllocationsLogResultApi> GetAllocationsLogAsync([Body] GetBonusAllocationsLogRequestApi requestApi, CancellationToken token);
        
    [Post("/BonusAllocation/GetAllocationsLogReportByFilter")]
    Task<GetAllocationsLogReportByFilterResultApi> GetAllocationsLogReportByFilterAsync([Body] GetAllocationsLogReportByFilterRequestApi requestApi, CancellationToken token);
        
    [Post("/BonusAllocation/GetCfdBonusEligibility/")]
    Task<GetCfdEligibleForBonusResultApi> GetCfdBonusEligibilityAsync([Body] GetEligibleForBonusRequestApi requestApi, CancellationToken token);
    
    [Post("/BonusAllocation/GrantCfdBonusToCustomers/")]
    Task<GrantCfdBonusToCustomerResultApi> GrantCfdBonusToCustomersAsync([Body] BonusGrantRequestApi requestApi, CancellationToken token);
    
    [Post("/BonusAllocation/CreateOngoingBonusAllocation")]
    Task<CreateBonusAllocationResultApi> CreateOngoingBonusAllocationAsync([Body] CreateOngoingBonusAllocationRequestApi requestApi, CancellationToken token);
    
    [Post("/BonusAllocation/CreateCashBonusAllocation")]
    Task<CreateBonusAllocationResultApi> CreateCashBonusAllocationAsync([Body] CreateCashBonusAllocationRequestApi requestApi, CancellationToken token);
    
    [Post("/BonusAllocation/CreateInitialDepositBonusAllocation")]
    Task<CreateBonusAllocationResultApi> CreateInitialDepositBonusAllocationAsync([Body] CreateInitialDepositBonusAllocationRequestApi requestApi, CancellationToken token);
}
public interface IBonusHealthClientRefit
{
    [Get("/Health")]
    Task<BonusHealthResultApi> GetHealthAsync(CancellationToken token);
}

public interface IBonusAllocationClient
{
    Task<BonusSummaryResultApi> GetSummaryAsync(BonusSummaryRequestApi requestApi, CancellationToken token);
    Task<BonusAllocationResultApi> GetAllocationsAsync(BonusAllocationRequestApi requestApi, CancellationToken token);
    Task<BonusAllocationResultApi> GetAllocationsSnapshotAsync(BonusAllocationSnapshotRequestApi requestApi, CancellationToken token);
    Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalAllocatedAmountByFilterAsync([Body] GetAllocationsTotalAllocatedAmountByFilterRequestApi requestApi, CancellationToken token);
    Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalRemainingAmountByFilterAsync([Body] GetAllocationsTotalRemainingAmountByFilterRequestApi requestApi, CancellationToken token);
    Task<GetBonusAllocationsLogResultApi> GetAllocationsLogAsync(GetBonusAllocationsLogRequestApi requestApi, CancellationToken token);
    Task<GetAllocationsLogReportByFilterResultApi> GetAllocationsLogReportByFilterAsync([Body] GetAllocationsLogReportByFilterRequestApi requestApi, CancellationToken token);
    Task<CreateBonusAllocationResultApi> CreateOngoingBonusAllocationAsync(CreateOngoingBonusAllocationRequestApi requestApi, CancellationToken token);
    Task<CreateBonusAllocationResultApi> CreateInitialDepositBonusAllocationAsync(CreateInitialDepositBonusAllocationRequestApi requestApi, CancellationToken token);    Task<CreateBonusAllocationResultApi> CreateCashBonusAllocationAsync(CreateCashBonusAllocationRequestApi requestApi, CancellationToken token);
    Task<GrantCfdBonusToCustomerResultApi> GrantCfdBonusToCustomersAsync(BonusGrantRequestApi requestApi, CancellationToken token);
    Task<GetCfdEligibleForBonusResultApi> GetCfdBonusEligibilityAsync([Body] GetEligibleForBonusRequestApi requestApi, CancellationToken token);
}

public interface IBonusHealthClient
{
    Task<BonusHealthResultApi> GetHealthAsync(CancellationToken token);
}


public class BonusAllocationClient : IBonusAllocationClient
{
    private readonly IBonusAllocationClientRefit _bonusAllocationClientRefit;

    public BonusAllocationClient(IBonusAllocationClientRefit bonusAllocationClientRefit)
    {
            _bonusAllocationClientRefit = bonusAllocationClientRefit;
        }

    public async Task<BonusSummaryResultApi> GetSummaryAsync(BonusSummaryRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusAllocationClientRefit.GetSummaryAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new BonusSummaryResultApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

    public async Task<BonusAllocationResultApi> GetAllocationsAsync(BonusAllocationRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusAllocationClientRefit.GetAllocationsAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new BonusAllocationResultApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
    
    public async Task<BonusAllocationResultApi> GetAllocationsSnapshotAsync([Body] BonusAllocationSnapshotRequestApi requestApi,
        CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.GetAllocationsSnapshotAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            return new BonusAllocationResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalAllocatedAmountByFilterAsync(GetAllocationsTotalAllocatedAmountByFilterRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.GetAllocationsTotalAllocatedAmountByFilterAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            return new GetAllocationsTotalAmountByFilterResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    public async Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalRemainingAmountByFilterAsync(GetAllocationsTotalRemainingAmountByFilterRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.GetAllocationsTotalRemainingAmountByFilterAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            return new GetAllocationsTotalAmountByFilterResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<GetBonusAllocationsLogResultApi> GetAllocationsLogAsync(GetBonusAllocationsLogRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusAllocationClientRefit.GetAllocationsLogAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBonusAllocationsLogResultApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

    public async Task<GetAllocationsLogReportByFilterResultApi> GetAllocationsLogReportByFilterAsync(GetAllocationsLogReportByFilterRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.GetAllocationsLogReportByFilterAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            return new GetAllocationsLogReportByFilterResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<CreateBonusAllocationResultApi> CreateOngoingBonusAllocationAsync(
        CreateOngoingBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.CreateOngoingBonusAllocationAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e) when (e is TaskCanceledException or HttpRequestException)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.ConnectivityError
            };
        }
        catch (Exception e)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.UnexpectedError
            };
        }
    }

    public async Task<CreateBonusAllocationResultApi> CreateInitialDepositBonusAllocationAsync(CreateInitialDepositBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.CreateInitialDepositBonusAllocationAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e) when (e is TaskCanceledException or HttpRequestException)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.ConnectivityError
            };
        }
        catch (Exception e)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.UnexpectedError
            };
        }
    }

    public async Task<CreateBonusAllocationResultApi> CreateCashBonusAllocationAsync(
        CreateCashBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.CreateCashBonusAllocationAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e) when (e is TaskCanceledException or HttpRequestException)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.ConnectivityError
            };
        }
        catch (Exception e)
        {
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.UnexpectedError
            };
        }
    }

    public async Task<GetCfdEligibleForBonusResultApi> GetCfdBonusEligibilityAsync(GetEligibleForBonusRequestApi requestApi, CancellationToken token)
    {
        try
        {
            return await _bonusAllocationClientRefit.GetCfdBonusEligibilityAsync(requestApi, token).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            return new GetCfdEligibleForBonusResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<GrantCfdBonusToCustomerResultApi> GrantCfdBonusToCustomersAsync(BonusGrantRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusAllocationClientRefit.GrantCfdBonusToCustomersAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GrantCfdBonusToCustomerResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
}

public class BonusHealthClient : IBonusHealthClient
{
    private readonly IBonusHealthClientRefit _bonusHealthClientRefit;

    public BonusHealthClient(IBonusHealthClientRefit bonusHealthClientRefit)
    {
            _bonusHealthClientRefit = bonusHealthClientRefit;
        }

    public async Task<BonusHealthResultApi> GetHealthAsync(CancellationToken token)
    {
            try
            {
                return await _bonusHealthClientRefit.GetHealthAsync(token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new BonusHealthResultApi
                {
                    IsHealthy = false,
                    Description = "Exception: " + e.Message
                };
            }
        }
}