using System.ComponentModel.DataAnnotations;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

public class UpdateBonusConfigurationRequestApi
{
    [Required]
    public long BonusConfigurationId { get; set; }
    [Required]
    public uint CurrentRevision { get; set; }
    [Required]
    [EnumDataType(typeof(EBonusEventType))]
    public EBonusEventType EventType { get; set; }
    [Required]
    [EnumDataType(typeof(EBonusType))]
    public EBonusType BonusType { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public bool IsEnabled { get; set; }
    public decimal? MinDepositAmountInUsd { get; set; }
    [Required]
    public decimal BonusAmountInUsd { get; set; }
    public uint? TimeToLiveDays { get; set; }
    [Required]
    [EnumDataType(typeof(EProductType))]
    public EProductType ProductType { get; set; }
    [Required]
    [EnumDataType(typeof(ERegulationType))]
    public ERegulationType RegulationType { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; }
    public uint? MaxBonusCountPerUser { get; set; }
    public decimal? SupportAgentMaxPercentage { get; set; }
    public decimal? SupportManagerMaxPercentage { get; set; }
    public string BonusCode { get; set; }
}