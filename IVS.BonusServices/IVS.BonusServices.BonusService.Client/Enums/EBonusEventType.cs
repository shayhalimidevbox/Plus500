using System.Linq;
using IVS.Infrastructure.NetExtensions.Extensions;

namespace IVS.BonusServices.BonusService.Client.Enums;

public enum EBonusEventType : short
{
    InitialDeposit,
    // Obsolete
    OngoingDeposit,
    // Obsolete
    AutomaticRetention,
    OngoingBonus,
    InviteAFriend
}

public static class EBonusEventTypeExtensions
{
    public static readonly EBonusEventType[] OngoingBonusMechanismEvents = 
    {
        EBonusEventType.OngoingBonus,
        EBonusEventType.InviteAFriend
    };
    
    public static string ToDescription(this EBonusEventType eventType)
    {
        return $" - {eventType.Wordify()}";
    }
    
    public static bool IsOngoingBonusMechanism(this EBonusEventType eventType)
    {
        return OngoingBonusMechanismEvents.Contains(eventType);
    }
}