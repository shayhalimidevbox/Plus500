namespace IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi
{
    public class BonusGrantedInfoApi
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public int GivenBonusId { get; set; }
        public EUserBonusStatus Status { get; set; }
    }
}