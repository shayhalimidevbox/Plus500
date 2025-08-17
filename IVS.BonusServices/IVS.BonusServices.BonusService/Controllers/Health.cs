using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using IVS.Logging;
using AutoMapper;

namespace IVS.BonusServices.BonusService.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly IHealthProcessor _healthProcessor;
        private readonly ILogger<HealthController> _logger;
        private readonly IMapper _mapper;


        public HealthController(IHealthProcessor healthProcessor, ILogger<HealthController> logger, IMapper mapper)
        {
            _healthProcessor = healthProcessor;
            _logger = logger;
            _mapper = mapper;
        }
        [Route("")]
        [HttpGet]
        public async Task<BonusHealthResultApi> CheckHealth(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _healthProcessor.CheckHealth(cancellationToken);
                return _mapper.Map<BonusHealthResultApi>(response);
            }
            catch (Exception e)
            {
                Activity.Current.AddExceptionAsError(e);
                _logger.LogError(StructuredLog
                    .Message("Failed")
                    .AddException(e));
                return new BonusHealthResultApi
                {
                    IsHealthy = false,
                    Description = "Exception: " + e.Message
                };
            }
        }
    }
}
