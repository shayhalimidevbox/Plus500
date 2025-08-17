using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.Logging;
using System.Diagnostics;
using IVS.BonusServices.BonusService.Extensions;

namespace IVS.BonusServices.BonusService.Services.Futures;

public interface IFuturesDepositHandler
{
    Task HandleDepositEventAsync(DepositEvent depositEvent);
}

public class FuturesDepositHandler : IFuturesDepositHandler
{
    private readonly ILogger<FuturesEventConsumer> _logger;
    private readonly IBonusAllocationService _bonusAllocationService;

    public FuturesDepositHandler(ILogger<FuturesEventConsumer> logger, IBonusAllocationService bonusAllocationService)
    {
        _logger = logger;
        _bonusAllocationService = bonusAllocationService;
    }

    public async Task HandleDepositEventAsync(DepositEvent depositEvent)
    {
        _logger.LogDebug(StructuredLog.Message("Received deposit event")
            .AddUserRoleId(depositEvent.UserRoleId));
        Activity.Current
            .AddUserRoleId(depositEvent.UserRoleId)
            .AddProductType(depositEvent.ProductType.ToString());
        using var cts = new CancellationTokenSource(30000);

        var result = await _bonusAllocationService.TryAllocateAsync(new CreateDepositBasedAllocationRequest
        {
            UserRoleId = depositEvent.UserRoleId,
            ProductType = depositEvent.ProductType,
            RegulationType = depositEvent.RegulationType,
            PreFirstDeposit = depositEvent.IsFirstDeposit,
            DepositAmountInUserCurrency = depositEvent.DepositAmount,
            BonusCode = depositEvent.BonusCode,
        }, cts.Token);
        if (!result.IsSuccess)
        {
            _logger.LogInformation(StructuredLog
                .Message($"no matching bonus configuration for {depositEvent.DumpObject()}. Error Message: {result.ErrorMessage}. Error Type: {result.ErrorType}")
                .AddUserRoleId(depositEvent.UserRoleId)
                .AddProductType(depositEvent.ProductType.ToString()));
        }
    }
}