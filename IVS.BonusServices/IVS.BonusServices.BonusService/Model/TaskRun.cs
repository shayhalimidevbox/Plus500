namespace IVS.BonusServices.BonusService.Model;

public class TaskRun
{
    public string TaskRunId { get; set; } = null!;
    public DateTime LastStartTime { get; set; }
    public string InstanceName { get; set; } = null!;
}