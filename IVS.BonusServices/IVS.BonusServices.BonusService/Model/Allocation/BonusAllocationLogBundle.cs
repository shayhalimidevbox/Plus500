using IVS.BonusServices.BonusService.Model.Configuration;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationLogBundle
{
    public BonusAllocationLog BonusAllocationLog { get; set; } = null!;
    public BonusConfigurationLog BonusConfigurationLog { get; set; } = null!;
}