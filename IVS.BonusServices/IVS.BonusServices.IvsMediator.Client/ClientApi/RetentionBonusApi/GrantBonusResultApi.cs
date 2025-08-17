using System.Collections.Generic;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi
{
    public class GrantBonusResultApi
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public List<BonusGrantedInfoApi> Output { get; set; }
    }
}