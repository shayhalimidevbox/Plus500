using IVS.BonusServices.BonusService.Model.Configuration;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationBundle
{
    public BonusAllocation BonusAllocation { get; set; } = null!;
    public BonusConfigurationLog BonusConfigurationLog { get; set; } = null!;
}