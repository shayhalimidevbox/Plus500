using IVS.BonusServices.BonusService.Configuration;
using System.Data;
using AutoMapper;
using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Repositories;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Services;

public interface ITaskRunRegistry
{
    Task<bool> TryRegisterForTaskRunAsync(string taskId, TimeSpan interval, CancellationToken token);
}

public class TaskRunRegistry : ITaskRunRegistry
{
    private readonly IMapper _mapper;
    private readonly ITaskRunRepository _taskRunRepository;
    private readonly ServiceIdentityOptions _serviceIdentityOptions;
    private readonly ILogger<TaskRunRegistry> _logger;
    private static readonly TimeSpan Tolerance = TimeSpan.FromSeconds(10);

    public TaskRunRegistry(ITaskRunRepository taskRunRepository, IOptions<ServiceIdentityOptions> serviceIdentityOptions, IMapper mapper, ILogger<TaskRunRegistry> logger)
    {
        _mapper = mapper;
        _logger = logger;
        _taskRunRepository = taskRunRepository;
        _serviceIdentityOptions = serviceIdentityOptions.Value;
    }

    public async Task<bool> TryRegisterForTaskRunAsync(string taskId, TimeSpan interval, CancellationToken token)
    {
        try
        {
            var taskRun = await _taskRunRepository.GetByIdAsync(taskId, token);
            if (taskRun == null)
            {
                await _taskRunRepository.InsertAsync(new TaskRun
                {
                    TaskRunId = taskId,
                    InstanceName = _serviceIdentityOptions.IdentityName,
                    LastStartTime = DateTime.UtcNow
                }, token);
            }
            else if (DateTime.UtcNow - taskRun.LastStartTime < interval.Subtract(Tolerance))
            {
                _logger.LogInformation($"skip register for task run, last run {taskRun.LastStartTime} {taskId}");
                return false;
            }
            else
            {
                var modifiedTaskRun = _mapper.Map<TaskRun>(taskRun);
                modifiedTaskRun.LastStartTime = DateTime.UtcNow;
                modifiedTaskRun.InstanceName = _serviceIdentityOptions.IdentityName;
                await _taskRunRepository.UpdateAsync(taskRun, modifiedTaskRun, token);
            }
            _logger.LogInformation($"instance registered for task run: {taskId}");
            return true;
        }
        catch (DBConcurrencyException)
        {
            _logger.LogInformation($"another instance already registered for task run: {taskId}");
            return false;
        }
    }
}