using IVS.BonusServices.BonusService.Client.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace IVS.BonusServices.BonusService.Repositories.Dal;

[Index(nameof(UserRoleId))]
[Index(nameof(Status))]
public class BonusAllocation
{
    [Key]
    public long BonusAllocationId { get; set; }
    public DateTime CreationDate { get; set; }
    [ConcurrencyCheck]
    public DateTime LastUpdateDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public long BonusConfigurationId { get; set; }
    public uint Revision { get; set; }
    public long UserRoleId { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal BonusAmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    [ForeignKey($"{nameof(BonusConfigurationId)}, {nameof(Revision)}")]
    public BonusConfigurationLog BonusConfigurationLog { get; set; } = null!;
    [StringLength(500)]
    public string? Comment { get; set; }
    public int? AssignedByAdminId { get; set; } 
}