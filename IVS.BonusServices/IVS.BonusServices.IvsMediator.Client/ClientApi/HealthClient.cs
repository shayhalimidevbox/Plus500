using System.Net.Http;
using System.Threading.Tasks;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public class HealthClient : IHealthClient
    {
        private readonly HttpClient _httpClient;

        public HealthClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> IsHealthy()
        {
            try
            {
                var checkLiveStatus = await _httpClient.GetAsync("/checklivestatus");
                var response = await checkLiveStatus.Content.ReadAsStringAsync();
                return response.Contains("MEMBER_OK");
            }
            catch
            {
                return false;
            }
        }
    }

    public interface IHealthClient
    {
        Task<bool> IsHealthy();
    }
}