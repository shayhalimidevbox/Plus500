using System.Linq;

namespace IVS.BonusServices.BonusService.Client.Enums;

public enum EBonusType : short
{
    CommissionCredit,
    Cash
}

public static class EBonusTypeExtensions
{
    private static readonly EBonusEventType[] CashEvents =
    [
        EBonusEventType.InviteAFriend
    ];

    private static readonly EBonusEventType[] CommissionCreditEvents = 
    {
        EBonusEventType.InitialDeposit,
        EBonusEventType.OngoingDeposit,
        EBonusEventType.AutomaticRetention,
        EBonusEventType.OngoingBonus,
        EBonusEventType.InviteAFriend
    };
    
    public static bool IsContainingEvent(this EBonusType eventType, EBonusEventType bonusEvent)
    {
        return eventType switch
        {
            EBonusType.Cash => CashEvents.Contains(bonusEvent),
            EBonusType.CommissionCredit => CommissionCreditEvents.Contains(bonusEvent),
            _ => false
        };
    }
}