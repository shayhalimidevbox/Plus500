using IVS.BonusServices.BonusService.Client.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Repositories.Dal;

[PrimaryKey(nameof(BonusConfigurationId), nameof(Revision))]
public class BonusConfigurationLog
{
    public long BonusConfigurationId { get; set; }
    public uint Revision { get; set; }
    public EBonusEventType EventType { get; set; }
    public DateTime CreationDate { get; set; }
    public EBonusType BonusType { get; set; }
    [StringLength(50)]
    public string Name { get; set; } = null!;
    public bool IsEnabled { get; set; }
    public decimal? MinDepositAmountInUsd { get; set; }
    public decimal BonusAmountInUsd { get; set; }
    public uint? TimeToLiveDays { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; }
    public uint? MaxBonusCountPerUser { get; set; }
    public decimal? SupportAgentMaxPercentage { get; set; }
    public decimal? SupportManagerMaxPercentage { get; set; }
    [StringLength(50)]
    public string? BonusCode { get; set; }
}