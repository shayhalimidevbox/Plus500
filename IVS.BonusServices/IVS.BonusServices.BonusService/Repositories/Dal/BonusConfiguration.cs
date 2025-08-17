using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Repositories.Dal;

public class BonusConfiguration
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]

    public long BonusConfigurationId { get; set; }
    [ConcurrencyCheck]
    public uint Revision { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public EBonusEventType EventType { get; set; }
    public EBonusType BonusType { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public decimal? MinDepositAmountInUsd { get; set; }
    public decimal BonusAmountInUsd { get; set; }
    public uint? TimeToLiveDays { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; }

    [ForeignKey($"{nameof(BonusConfigurationId)}, {nameof(Revision)}")]
    public BonusConfigurationLog BonusConfigurationLog { get; set; } = null!;
    public uint? MaxBonusCountPerUser { get; set; }
    public decimal? SupportAgentMaxPercentage { get; set; }
    public decimal? SupportManagerMaxPercentage { get; set; }
    [StringLength(50)]
    public string? BonusCode { get; set; }
}