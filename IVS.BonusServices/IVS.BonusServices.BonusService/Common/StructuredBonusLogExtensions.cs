using IVS.Enums;
using IVS.Logging;

namespace IVS.BonusServices.BonusService.Common;

public static class StructuredBonusLogExtensions
{
    private static readonly StructuredLogKey CustomerId = new("CustomerId");
    private static readonly StructuredLogKey BonusId = new("BonusId");
    private static readonly StructuredLogKey BonusRequestStatus = new("BonusStatus");
    private static readonly StructuredLogKey IsApprovedProAccount = new("IsApprovedProAccount");
    private static readonly StructuredLogKey RegulationStatus = new("RegulationStatus");
        
    public static StructuredLog AddCustomerId(this StructuredLog log, int value) =>
        log.AddLogPart(CustomerId, value); 
    
    public static StructuredLog AddBonusId(this StructuredLog log, int value) =>
        log.AddLogPart(BonusId, value);
      
    public static StructuredLog AddBonusRequestStatus(this StructuredLog log, string value) =>
        log.AddLogPart(BonusRequestStatus, value);
    
    public static StructuredLog AddRegulationStatus(this StructuredLog log, EUserRegulationStatus? value) => 
        log.AddLogPart(RegulationStatus, value.ToString());
    
    public static StructuredLog AddIsApprovedProAccount(this StructuredLog log, bool value) =>
        log.AddLogPart(IsApprovedProAccount, value.ToString());
}