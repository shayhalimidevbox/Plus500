using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.FuturesTradingServices.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace IVS.BonusServices.BonusService.Repositories;

public interface IBonusAllocationRepository
{
    Task<long> InsertAsync(BonusAllocation entity, CancellationToken token);
    Task UpdateByCachedCopyAsync(BonusAllocation cachedEntity, BonusAllocation entity, long? triggerId, CancellationToken token);
    Task<GetBonusAllocationsFilteredResult> GetFilteredAsync(GetBonusAllocationsFilteredRequest request,
        CancellationToken token);
    Task<List<BonusAllocationLogBundle>> GetFilteredLogsAsync(GetBonusAllocationsLogRequest request,
        CancellationToken token);
    Task<decimal> GetLogsTotalAmountByFilter(GetLogsTotalAmountByFilterRequest request, CancellationToken token);
    Task<GetBonusAllocationsFilteredResult> GetSnapshotRecordsAsync(GetBonusAllocationSnapshotRequest request,
        CancellationToken token);
    Task<Dictionary<long, BonusAllocationAmountSnapshot>> GetAllocationsAmountsSnapshotAsync(GetBonusAllocationsAmountsSnapshotRequest request, CancellationToken token);
    Task<decimal> GetTotalAmountInUserCurrencyByFilterAsync(GetAllocationsTotalAmountByFilterRequest request, CancellationToken token);
    Task<GetAllocationsLogReportByFilterResult> GetAllocationsLogReportByFilterAsync(GetAllocationsLogReportByFilterRequest request, CancellationToken token);
    void Clear();
    Task CompleteAsync(CancellationToken token);
}
public class BonusAllocationRepository : IBonusAllocationRepository
{
    private readonly IMapper _mapper;
    private readonly BonusDbContext _dbContext;

    public BonusAllocationRepository(IMapper mapper, BonusDbContext dbContext)
    {
        _mapper = mapper;
        _dbContext = dbContext;
    }

    public async Task<long> InsertAsync(BonusAllocation entity, CancellationToken token)
    {
        var dalEntity = _mapper.Map<Dal.BonusAllocation>(entity);
        await _dbContext.BonusAllocations.AddAsync(dalEntity, token);
        var bonusAllocationLog = _mapper.Map<Dal.BonusAllocationLog>(entity);
        bonusAllocationLog.BonusAllocation = dalEntity;
        bonusAllocationLog.AmountInUserCurrency = dalEntity.BonusAmountInUserCurrency - dalEntity.RemainingAmountInUserCurrency;
        await _dbContext.BonusAllocationsLog.AddAsync(bonusAllocationLog, token);
        await _dbContext.CompleteAsync(token);
        return dalEntity.BonusAllocationId;
    }

    public async Task UpdateByCachedCopyAsync(BonusAllocation cachedEntity, BonusAllocation entity, long? triggerId,
        CancellationToken token)
    {
        var cachedDalEntity = _mapper.Map<Dal.BonusAllocation>(cachedEntity);
        var dalEntity = _mapper.Map<Dal.BonusAllocation>(entity);
        var entityEntry = _dbContext.ChangeTracker.Entries<Dal.BonusAllocation>()
            .FirstOrDefault(entry => entry.Entity.BonusAllocationId == entity.BonusAllocationId);

        if (entityEntry == null)
        {
            _dbContext.BonusAllocations.Attach(cachedDalEntity).CurrentValues.SetValues(dalEntity);
        }
        else
        {
            entityEntry.CurrentValues.SetValues(dalEntity);
        }
        var bonusAllocationLog = _mapper.Map<Dal.BonusAllocationLog>(entity);
        bonusAllocationLog.TriggerId = triggerId;
        bonusAllocationLog.AmountInUserCurrency = dalEntity.RemainingAmountInUserCurrency - cachedDalEntity.RemainingAmountInUserCurrency;
        await _dbContext.BonusAllocationsLog.AddAsync(bonusAllocationLog, token);
    }

    public async Task<GetBonusAllocationsFilteredResult> GetFilteredAsync(GetBonusAllocationsFilteredRequest request,
        CancellationToken token)
    {
        var dbQuery = _dbContext.BonusAllocations.AsQueryable();
        
        if (request.MinExpiryDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.ExpiryDate >= request.MinExpiryDate);
        }
        
        if (request.MaxExpiryDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.ExpiryDate <= request.MaxExpiryDate);
        }

        if (request.MinCreationDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.CreationDate >= request.MinCreationDate);
        }

        if (request.MaxCreationDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.CreationDate <= request.MaxCreationDate);
        }

        if (request.MinModifiedDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.LastUpdateDate >= request.MinModifiedDate);
        }

        if (request.MaxModifiedDate != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.LastUpdateDate <= request.MaxModifiedDate);
        }
        
        if (request.BonusTypes?.Any() == true)
        {
            dbQuery = dbQuery.Where(dbAllocation =>
                request.BonusTypes.Contains(dbAllocation.BonusConfigurationLog.BonusType));
        }

        if (request.BonusEventTypes?.Any() == true)
        {
            dbQuery = dbQuery.Where(dbAllocation =>
                request.BonusEventTypes.Contains(dbAllocation.BonusConfigurationLog.EventType));
        }

        if (request.Status?.Any() == true)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => request.Status.Contains(dbAllocation.Status));
        }

        if (request.UserRoleId != null)
        {
            dbQuery =
                dbQuery.Where(dbAllocation => dbAllocation.UserRoleId == request.UserRoleId);
        }
        
        if (request.UserRoleIds?.Any() == true)
        {
            dbQuery = dbQuery.Where(dbAllocation => request.UserRoleIds.Contains(dbAllocation.UserRoleId));
        }

        if (request.AllocationIds?.Any() == true)
        {
            dbQuery = dbQuery.Where(dbAllocation => request.AllocationIds.Contains(dbAllocation.BonusAllocationId));
        }
        
        if (request.BonusConfigurationId != null)
        {
            dbQuery = dbQuery.Where(dbAllocation => dbAllocation.BonusConfigurationLog.BonusConfigurationId == request.BonusConfigurationId);
        }

        if (!request.BonusCode.IsNullOrEmpty())
        {
            dbQuery = dbQuery.Where(dbAllocation => dbAllocation.BonusConfigurationLog.BonusCode == request.BonusCode);
        }
        
        if (request.HasBonusCode.HasValue)
        {
            dbQuery = dbQuery.Where(dbAllocation => 
                (dbAllocation.BonusConfigurationLog.BonusCode != null && dbAllocation.BonusConfigurationLog.BonusCode != "")
                      == request.HasBonusCode.Value);
        }

        if (request is { IsDescending: not null, OrderBy: not null })
        {
            dbQuery = request.OrderBy switch
            {
                EGetAllocationsOrderBy.Status when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.Status),
                EGetAllocationsOrderBy.Status => dbQuery.OrderBy(record => record.Status),
                EGetAllocationsOrderBy.UserRoleId when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.UserRoleId),
                EGetAllocationsOrderBy.UserRoleId => dbQuery.OrderBy(record => record.UserRoleId),
                EGetAllocationsOrderBy.BonusId when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusAllocationId),
                EGetAllocationsOrderBy.BonusId => dbQuery.OrderBy(record => record.BonusAllocationId),
                EGetAllocationsOrderBy.BonusType when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusConfigurationLog.BonusType),
                EGetAllocationsOrderBy.BonusType => dbQuery.OrderBy(record => record.BonusConfigurationLog.BonusType),
                EGetAllocationsOrderBy.BonusEventType when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusConfigurationLog.EventType),
                EGetAllocationsOrderBy.BonusEventType => dbQuery.OrderBy(record => record.BonusConfigurationLog.EventType),
                EGetAllocationsOrderBy.InitialAmount when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusAmountInUserCurrency),
                EGetAllocationsOrderBy.InitialAmount => dbQuery.OrderBy(record => record.BonusAmountInUserCurrency),
                EGetAllocationsOrderBy.RemainingAmount when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.RemainingAmountInUserCurrency),
                EGetAllocationsOrderBy.RemainingAmount => dbQuery.OrderBy(record => record.RemainingAmountInUserCurrency),
                EGetAllocationsOrderBy.AccumulatedAmount when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusAmountInUserCurrency - record.RemainingAmountInUserCurrency),
                EGetAllocationsOrderBy.AccumulatedAmount => dbQuery.OrderBy(record => record.BonusAmountInUserCurrency - record.RemainingAmountInUserCurrency),
                EGetAllocationsOrderBy.CreationDate when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.CreationDate),
                EGetAllocationsOrderBy.CreationDate => dbQuery.OrderBy(record => record.CreationDate),
                EGetAllocationsOrderBy.ModificationDate when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.LastUpdateDate),
                EGetAllocationsOrderBy.ModificationDate => dbQuery.OrderBy(record => record.LastUpdateDate),
                EGetAllocationsOrderBy.ExpiryDate when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.ExpiryDate),
                EGetAllocationsOrderBy.ExpiryDate => dbQuery.OrderBy(record => record.ExpiryDate),
                EGetAllocationsOrderBy.BonusCode when request.IsDescending.Value => dbQuery.OrderByDescending(record => record.BonusConfigurationLog.BonusCode ?? string.Empty),
                EGetAllocationsOrderBy.BonusCode => dbQuery.OrderBy(record => record.BonusConfigurationLog.BonusCode ?? string.Empty),
                _ => throw new ArgumentOutOfRangeException()
            };   
        }
        
        BonusAllocationCalcTotal? calcTotalAmounts = null;
        if (request.CalcTotal)
        {
            var totalBonusAmountInUserCurrency = await dbQuery.SumAsync(dbAllocation => dbAllocation.BonusAmountInUserCurrency, token);
            var totalRemainingAmountInUserCurrency = await dbQuery.SumAsync(dbAllocation => dbAllocation.RemainingAmountInUserCurrency, token);
            calcTotalAmounts = new BonusAllocationCalcTotal
            {
                TotalBonusAmountInUserCurrency = totalBonusAmountInUserCurrency,
                TotalRemainingAmountInUserCurrency = totalRemainingAmountInUserCurrency,
                TotalAccumulatedAmountInUserCurrency = totalBonusAmountInUserCurrency - totalRemainingAmountInUserCurrency
            };
        }
        
        int? totalRecords = null;
        if (request is { StartIndex: not null, MaximumRecords: not null })
        {
            totalRecords = await dbQuery.CountAsync(token);
            dbQuery = dbQuery.Skip(request.StartIndex.Value).Take(request.MaximumRecords.Value);
        }
        
        dbQuery = dbQuery.Include(dbAllocation => dbAllocation.BonusConfigurationLog)
            .AsSplitQuery();
        var dbAllocations = await dbQuery.ToListAsync(token);
        
        var result = new GetBonusAllocationsFilteredResult
        {
            IsSuccess = true,
            Records = _mapper.Map<List<BonusAllocationBundle>>(dbAllocations),
            TotalRecords = totalRecords,
            CalcTotalAmounts = calcTotalAmounts
        };
        
        return result;
    }

    public async Task<List<BonusAllocationLogBundle>> GetFilteredLogsAsync(GetBonusAllocationsLogRequest request, CancellationToken token)
    {
        var dbQuery = _dbContext.BonusAllocationsLog.AsQueryable();
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.BonusAllocation.UserRoleId == request.UserRoleId);
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.CreationDate > request.From);
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.CreationDate < request.To);
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.Status == EBonusAllocationStatus.PartiallyUsed ||
                                                   dbAllocationLog.Status == EBonusAllocationStatus.Fulfilled);
        dbQuery = dbQuery.Include(dbAllocation => dbAllocation.BonusAllocation.BonusConfigurationLog)
            .AsSplitQuery();
        var dbAllocationsLog = await dbQuery.ToListAsync(token);
        return _mapper.Map<List<BonusAllocationLogBundle>>(dbAllocationsLog);
    }

    public async Task<GetBonusAllocationsFilteredResult> GetSnapshotRecordsAsync(GetBonusAllocationSnapshotRequest request, CancellationToken token)
    {  
        var dbQuery = _dbContext.BonusAllocations.AsQueryable();
        dbQuery = dbQuery.Where(row =>
                    ((row.Status == EBonusAllocationStatus.PartiallyUsed ||
                     row.Status == EBonusAllocationStatus.Allocated) && row.CreationDate < request.SnapshotDate) ||
                    (row.Status == EBonusAllocationStatus.Fulfilled && row.LastUpdateDate > request.SnapshotDate) ||
                    (row.Status == EBonusAllocationStatus.Expired && row.LastUpdateDate > request.SnapshotDate));
        
        int? totalRecords = null;
        if (request is { StartIndex: not null, MaximumRecords: not null })
        {
            totalRecords = await dbQuery.CountAsync(token);
            dbQuery = dbQuery.Skip(request.StartIndex.Value).Take(request.MaximumRecords.Value);
        }
        
        dbQuery = dbQuery.Include(dbAllocation => dbAllocation.BonusConfigurationLog)
            .AsSplitQuery();
        var dbAllocations = await dbQuery.ToListAsync(token);
        
        var result = new GetBonusAllocationsFilteredResult
        {
            IsSuccess = true,
            Records = _mapper.Map<List<BonusAllocationBundle>>(dbAllocations),
            TotalRecords = totalRecords,
        };
        
        return result;
         
    }
    public async Task<Dictionary<long, BonusAllocationAmountSnapshot>> GetAllocationsAmountsSnapshotAsync(
        GetBonusAllocationsAmountsSnapshotRequest request, CancellationToken token)
    {
        var listResult = new List<KeyValuePair<long, BonusAllocationAmountSnapshot>>();
        foreach (var idsChunk in request.BonusAllocationsIds.Chunk(200))
        {
            var dictBatch = await _dbContext.BonusAllocationsLog
                .Where(row => idsChunk.Contains(row.BonusAllocationId))
                .GroupBy(row => row.BonusAllocationId)
                .ToDictionaryAsync(
                    group => group.Key,
                    group =>
                    {
                        var lastUpdatedLog = group
                            .Where(row => row.CreationDate <= request.SnapshotDate)
                            .OrderByDescending(row => row.CreationDate)
                            .FirstOrDefault();

                        return lastUpdatedLog != null
                            ? new BonusAllocationAmountSnapshot
                            {
                                RemainingAmountInUserCurrency = lastUpdatedLog.RemainingAmountInUserCurrency,
                                Status = lastUpdatedLog.Status,
                                LastModificationDate = lastUpdatedLog.CreationDate
                            }
                            : null;
                    }, 
                    token);
            dictBatch = dictBatch
                .Where(kvp => kvp.Value != null) 
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            listResult = listResult.Concat(dictBatch).ToList();
        }
        return listResult.ToDictionary(x => x.Key, y => y.Value);
    }


    public async Task<decimal> GetTotalAmountInUserCurrencyByFilterAsync(GetAllocationsTotalAmountByFilterRequest request, CancellationToken token)
    {
        var records = _dbContext.BonusAllocations.Where(bonusAllocation => bonusAllocation.UserRoleId == request.UserRoleId);

        if (request.From != null)
        {
            records = records.Where(bonusAllocation => bonusAllocation.CreationDate > request.From);
        }
        if (request.To != null)
        {
            records = records.Where(bonusAllocation => bonusAllocation.CreationDate < request.To);
        }
        if (request.BonusType != null)
        {
            records = records.Where(bonusAllocation => bonusAllocation.BonusConfigurationLog.BonusType == request.BonusType);
        }
        if (request.BonusAllocationStatuses != null && request.BonusAllocationStatuses.Length != 0)
        {
            records = records.Where(bonusAllocation => request.BonusAllocationStatuses.Contains(bonusAllocation.Status));
        }

        if (request.GetRemainingAmount.HasValue && request.GetRemainingAmount.Value)
        {
            return await records.SumAsync(bonusAllocation => bonusAllocation.RemainingAmountInUserCurrency, token);
        }
        return await records.SumAsync(bonusAllocation => bonusAllocation.BonusAmountInUserCurrency, token);
    }

    public async Task<GetAllocationsLogReportByFilterResult> GetAllocationsLogReportByFilterAsync(GetAllocationsLogReportByFilterRequest request, CancellationToken token)
    {
        var allocationLogsQuery = _dbContext.BonusAllocationsLog.AsQueryable();
        if (request.BonusAllocationId != null)
        {
            allocationLogsQuery = allocationLogsQuery.Where(dbAllocationLog => 
                dbAllocationLog.BonusAllocation.BonusAllocationId == request.BonusAllocationId);
        }
        
        var totalRecords = await allocationLogsQuery.CountAsync(token);
        allocationLogsQuery = request.OrderBy switch
        {
            EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId when request.IsDescending => allocationLogsQuery.OrderByDescending(trade =>
                trade.BonusAllocationLogId),
            EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId => allocationLogsQuery.OrderBy(trade => trade.BonusAllocationLogId),
            _ => throw new ArgumentOutOfRangeException()
        };
        allocationLogsQuery = allocationLogsQuery.Skip(request.StartIndex).Take(request.MaximumRecords);
        var dalAllocationsLog = await allocationLogsQuery.ToListAsync(token);
        
        return new GetAllocationsLogReportByFilterResult
        {
            IsSuccess = true,
            Records = _mapper.Map<List<AllocationsLogRecord>>(dalAllocationsLog),
            TotalRecords = totalRecords
        };
    }

    public Task<decimal> GetLogsTotalAmountByFilter(GetLogsTotalAmountByFilterRequest request, CancellationToken token)
    {
        // Assume all users use USD currency
        var dbQuery = _dbContext.BonusAllocationsLog.AsQueryable();
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.CreationDate > request.From);
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.CreationDate < request.To);
        dbQuery = dbQuery.Where(dbAllocationLog => dbAllocationLog.Status == EBonusAllocationStatus.PartiallyUsed ||
                                                   dbAllocationLog.Status == EBonusAllocationStatus.Fulfilled);
        return dbQuery.SumAsync(log => log.AmountInUserCurrency, token);
    }

    public void Clear()
    {
        _dbContext.ChangeTracker.Clear();
    }

    public async Task CompleteAsync(CancellationToken token)
    {
        await _dbContext.CompleteAsync(token);
    }
}