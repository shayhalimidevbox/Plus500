using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.ScheduledTasks;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Services.Cache;
using IVS.BonusServices.BonusService.Services.Expiry;
using IVS.BonusServices.BonusService.Services.Futures;
using Microsoft.AspNetCore.Mvc;

namespace IVS.BonusServices.BonusService.Controllers;

[ApiController]
[Route("[controller]")]
public class MaintenanceController : ControllerBase
{
    private readonly IFuturesDepositHandler _futuresDepositHandler;
    private readonly IFuturesCommissionHandler _futuresCommissionHandler;
    private readonly IHostEnvironment _hostEnvironment;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IBonusAllocationHedge _bonusAllocationHedge;

    public MaintenanceController(IFuturesDepositHandler futuresDepositHandler, IHostEnvironment hostEnvironment, IFuturesCommissionHandler futuresCommissionHandler, IServiceScopeFactory serviceScopeFactory, IBonusAllocationHedge bonusAllocationHedge)
    {
        _futuresDepositHandler = futuresDepositHandler;
        _hostEnvironment = hostEnvironment;
        _futuresCommissionHandler = futuresCommissionHandler;
        _serviceScopeFactory = serviceScopeFactory;
        _bonusAllocationHedge = bonusAllocationHedge;
    }

    [HttpPost]
    [Route("OnFuturesDeposit")]
    public async Task<IActionResult> OnFuturesDepositAsync([FromBody] DepositEvent depositEvent)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }
        await _futuresDepositHandler.HandleDepositEventAsync(depositEvent);
        return Ok();
    }

    [HttpPost]
    [Route("OnCommissionEvent")]
    public async Task<IActionResult> OnCommissionEventAsync([FromBody] FuturesUserRoleCommissions commissionEvent)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }
        await _futuresCommissionHandler.HandleCommissionEventAsync(commissionEvent);
        return Ok();
    }

    [HttpPost]
    [Route("UpdateExpiredAllocations")]
    public async Task<IActionResult> UpdateExpiredAllocationsAsync(CancellationToken token)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }

        using var scope= _serviceScopeFactory.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IAllocationExpiryIterationProcessor>().UpdateExpiredAllocationsAsync(token);
        return Ok();
    }

    [HttpPost]
    [Route("SendPreExpiryNotifications")]
    public async Task<IActionResult> SendPreExpiryNotificationsAsync([FromQuery] int expiredInDays, CancellationToken token)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }

        using var scope = _serviceScopeFactory.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IAllocationPreExpiryIterationProcessor>().SendPreExpiryNotificationsAsync(DateTime.UtcNow, TimeSpan.FromDays(expiredInDays), token);
        return Ok();
    }

    [HttpPost]
    [Route("AlertHedgeAllocations")]
    public async Task<IActionResult> AlertHedgeAllocationsAsync(CancellationToken token)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }

        using var scope = _serviceScopeFactory.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IHedgeAllocationMonitorIteration>().ExecuteAsync(TimeSpan.Zero, token);
        return Ok();
    }

    [HttpPost]
    [Route("GetBonusAllocationHedge")]
    public async Task<AllocationHedgeMonthCache> GetBonusAllocationHedgeAsync(CancellationToken token)
    {
        return _bonusAllocationHedge.GetCurrentAllocationHedge();
    }

    [HttpPost]
    [Route("ResetHedgeAllocations")]
    public async Task<IActionResult> ResetHedgeAllocationsAsync(CancellationToken token)
    {
        if (_hostEnvironment.IsProduction())
        {
            return BadRequest("not supported in production env");
        }
        _bonusAllocationHedge.ResetHedgeAllocationsAsync();
        return Ok();
    }
}