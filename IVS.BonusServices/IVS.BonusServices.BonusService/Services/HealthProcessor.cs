using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.IvsMediator.Client.ClientApi;

namespace IVS.BonusServices.BonusService.Services
{
    public class HealthProcessor : IHealthProcessor
    {
        private readonly IBonusConfigurationRepository _bonusConfigurationRepository;
        private readonly IIvsMediatorServiceClient _ivsMediatorServiceClient;

        public HealthProcessor(IBonusConfigurationRepository bonusConfigurationRepository, IIvsMediatorServiceClient ivsMediatorServiceClient)
        {
            _bonusConfigurationRepository = bonusConfigurationRepository;
            _ivsMediatorServiceClient = ivsMediatorServiceClient;
        }

        public async Task<BonusHealthResult> CheckHealth(CancellationToken cancellationToken)
        {
            try
            {
                await _bonusConfigurationRepository.GetByIdAsync(0, cancellationToken);
            }
            catch (Exception ex)
            {
                return new BonusHealthResult
                {
                    IsHealthy = false,
                    Description = "Failed get to DB " + ex.Message
                };
            }

            try
            {
               var isMediatorHealth = await _ivsMediatorServiceClient.Health.IsHealthy();

               if (!isMediatorHealth)
               {
                   return new BonusHealthResult
                   {
                       IsHealthy = false,
                       Description = "Mediator unhealthy"
                   };
               }
            }
            catch (Exception ex)
            {
                return new BonusHealthResult
                {
                    IsHealthy = false,
                    Description = "Failed get to Mediator " + ex.Message
                };
            }

            return new BonusHealthResult
            {
                IsHealthy = true,
            };
        }
    }

    public interface IHealthProcessor
    {
        Task<BonusHealthResult> CheckHealth(CancellationToken cancellationToken);
    }

    public class BonusHealthResult
    {
        public bool IsHealthy { get; set; }
        public string Description { get; set; }
    }
}
