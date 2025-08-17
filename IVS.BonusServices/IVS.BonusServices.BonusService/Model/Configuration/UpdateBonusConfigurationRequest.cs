using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model.Configuration
{
    public class UpdateBonusConfigurationRequest
    {
        public long BonusConfigurationId { get; set; }
        public uint CurrentRevision { get; set; }
        public EBonusEventType EventType { get; set; }
        public EBonusType BonusType { get; set; }
        public string Name { get; set; } = null!;
        public bool IsEnabled { get; set; }
        public decimal? MinDepositAmountInUsd { get; set; }
        public decimal BonusAmountInUsd { get; set; }
        public uint? TimeToLiveDays { get; set; }
        public decimal? MaxAllocationAmountInUsd { get; set; }
        public ERegulationType RegulationType { get; set; }
        public EProductType ProductType { get; set; }
        public uint? MaxBonusCountPerUser { get; set; }
        public decimal? SupportAgentMaxPercentage { get; set; }
        public decimal? SupportManagerMaxPercentage { get; set; }
        public string? BonusCode { get; set; }
    }
}
