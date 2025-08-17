using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;

namespace IVS.BonusServices.IvsMediator.Models.CfdBonuses
{
    public class BonusGrantedResult
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int GivenBonusId { get; set; }
        public EUserBonusStatus Status { get; set; }
    }
}