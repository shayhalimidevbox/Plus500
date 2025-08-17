using System.Collections.Generic;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi
{
    public class GetBllBonusCacheTableResultApi : GetBllBonusCacheBaseResultApi
    {
        public List<BllCacheBonusTableRecordApi> Output { get; set; }
    }

   
}