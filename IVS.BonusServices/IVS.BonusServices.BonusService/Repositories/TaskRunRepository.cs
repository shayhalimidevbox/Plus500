using AutoMapper;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model;

namespace IVS.BonusServices.BonusService.Repositories
{

    public interface ITaskRunRepository
    {
        Task InsertAsync(TaskRun entity, CancellationToken token);
        Task UpdateAsync(TaskRun cachedEntity, TaskRun entity, CancellationToken token);
        Task<TaskRun?> GetByIdAsync(string id, CancellationToken token);
    }

    public class TaskRunRepository : ITaskRunRepository
    {
        private readonly IMapper _mapper;
        private readonly BonusDbContext _dbContext;
        public TaskRunRepository(IMapper mapper, BonusDbContext dbContext)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task InsertAsync(TaskRun entity, CancellationToken token)
        {
            var dalEntity = _mapper.Map<Repositories.Dal.TaskRun>(entity);
            await _dbContext.TaskRuns.AddAsync(dalEntity, token);
            await _dbContext.CompleteAsync(token);
        }

        public async Task UpdateAsync(TaskRun cachedEntity, TaskRun entity, CancellationToken token)
        {
            var cachedDalEntity = _mapper.Map<Dal.TaskRun>(cachedEntity);
            var dalEntity = _mapper.Map<Dal.TaskRun>(entity);
            var entityEntry = _dbContext.ChangeTracker.Entries<Dal.TaskRun>()
                .FirstOrDefault(entry => entry.Entity.TaskRunId == entity.TaskRunId);

            if (entityEntry == null)
            {
                _dbContext.TaskRuns.Attach(cachedDalEntity).CurrentValues.SetValues(dalEntity);
            }
            else
            {
                entityEntry.CurrentValues.SetValues(dalEntity);
            }
            await _dbContext.CompleteAsync(token);
        }

        public async Task<TaskRun?> GetByIdAsync(string id, CancellationToken token)
        {
            var dalEntity = await _dbContext.TaskRuns.FindAsync(new object[] { id }, token);
            return _mapper.Map<TaskRun?>(dalEntity);
        }
    }
}
