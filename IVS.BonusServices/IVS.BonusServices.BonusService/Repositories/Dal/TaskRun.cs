using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Repositories.Dal
{
    public class TaskRun
    {
        [Key]
        [StringLength(50)]
        public string TaskRunId { get; set; } = null!;
        [ConcurrencyCheck]
        public DateTime LastStartTime { get; set; }
        [StringLength(50)]
        public string InstanceName { get; set; } = null!;
    }
}
