using AutoMapper;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BonusConfiguration = IVS.BonusServices.BonusService.Model.Configuration.BonusConfiguration;

namespace IVS.BonusServices.BonusService.Repositories;

public interface IBonusConfigurationRepository
{
    Task<BonusConfiguration?> GetByIdAsync(long bonusConfigurationId, CancellationToken token);
    Task InsertAsync(BonusConfiguration entity, CancellationToken token);
    Task UpdateAsync(BonusConfiguration cachedEntity, BonusConfiguration entity, CancellationToken token);
    Task<long?> GetMaxBonusConfigurationIdAsync(CancellationToken token);

    Task<List<BonusConfiguration>> GetFilteredAsync(GetBonusConfigurationsFilteredRequest request, CancellationToken token);
}

public class BonusConfigurationRepository : IBonusConfigurationRepository
{
    private readonly IMapper _mapper;
    private readonly BonusDbContext _dbContext;

    public BonusConfigurationRepository(IMapper mapper, BonusDbContext dbContext)
    {
        _mapper = mapper;
        _dbContext = dbContext;
    }

    public async Task<BonusConfiguration?> GetByIdAsync(long bonusConfigurationId, CancellationToken token)
    {
        var dalEntity = await _dbContext.BonusConfigurations.FindAsync(bonusConfigurationId, token);
        return _mapper.Map<BonusConfiguration?>(dalEntity);
    }

    public async Task InsertAsync(BonusConfiguration entity, CancellationToken token)
    {
        var dalEntity = _mapper.Map<Dal.BonusConfiguration>(entity);
        await _dbContext.BonusConfigurations.AddAsync(dalEntity, token);
        var bonusConfigurationLog = _mapper.Map<Dal.BonusConfigurationLog>(entity);
        await _dbContext.BonusConfigurationsLog.AddAsync(bonusConfigurationLog, token);
        await _dbContext.CompleteAsync(token);
    }

    public async Task UpdateAsync(BonusConfiguration cachedEntity, BonusConfiguration entity, CancellationToken token)
    {
        var cachedDalEntity = _mapper.Map<Dal.BonusConfiguration>(cachedEntity);
        var dalEntity = _mapper.Map<Dal.BonusConfiguration>(entity);
        var entityEntry = _dbContext.ChangeTracker.Entries<Dal.BonusConfiguration>()
            .FirstOrDefault(entry => entry.Entity.BonusConfigurationId == entity.BonusConfigurationId);

        if (entityEntry == null)
        {
            _dbContext.BonusConfigurations.Attach(cachedDalEntity).CurrentValues.SetValues(dalEntity);
        }
        else
        {
            entityEntry.CurrentValues.SetValues(dalEntity);
        }
        var bonusConfigurationLog = _mapper.Map<Dal.BonusConfigurationLog>(entity);
        await _dbContext.BonusConfigurationsLog.AddAsync(bonusConfigurationLog, token);
        await _dbContext.CompleteAsync(token);
    }

    public async Task<long?> GetMaxBonusConfigurationIdAsync(CancellationToken token)
    {
        return (await _dbContext.BonusConfigurations.OrderByDescending(t => t.BonusConfigurationId)
            .FirstOrDefaultAsync(token))?.BonusConfigurationId;
    }

    public async Task<List<BonusConfiguration>> GetFilteredAsync(GetBonusConfigurationsFilteredRequest request, CancellationToken token)
    {
        IQueryable<Dal.BonusConfiguration> bonusConfigurationQuery = _dbContext.BonusConfigurations;
        if (request.HasBonusCode.HasValue)
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => 
                (bonusConfiguration.BonusCode != null && bonusConfiguration.BonusCode != "")
                == request.HasBonusCode.Value);
        }
        if (!request.BonusCode.IsNullOrEmpty())
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => bonusConfiguration.BonusCode == request.BonusCode);
        }
        if (request.IsEnabled != null)
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => bonusConfiguration.IsEnabled == request.IsEnabled);
        }
        if (request.EventType != null && request.EventType.Any())
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => request.EventType.Contains(bonusConfiguration.EventType));
        } 
        if (request.BonusType != null && request.BonusType.Any())
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => request.BonusType.Contains(bonusConfiguration.BonusType));
        }
        if (!string.IsNullOrEmpty(request.Name))
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => bonusConfiguration.Name.Contains(request.Name));
        }
        if (request.BonusConfigurationId != null)
        {
            bonusConfigurationQuery = bonusConfigurationQuery.Where(bonusConfiguration => bonusConfiguration.BonusConfigurationId == request.BonusConfigurationId);
        }
        return _mapper.Map<List<BonusConfiguration>>(await bonusConfigurationQuery.ToListAsync(token));
    }
}