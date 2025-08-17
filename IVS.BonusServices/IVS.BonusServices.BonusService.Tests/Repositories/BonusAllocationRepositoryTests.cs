using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using System.Threading;
using System;
using IVS.FuturesTradingServices.Enums;
using Microsoft.EntityFrameworkCore;
using BonusConfiguration = IVS.BonusServices.BonusService.Repositories.Dal.BonusConfiguration;
using BonusConfigurationLog = IVS.BonusServices.BonusService.Repositories.Dal.BonusConfigurationLog;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusService.Tests.Repositories;

[TestClass]
public class BonusAllocationRepositoryTests
{
    private readonly IMapper _mapper;
    private BonusAllocationRepository _bonusAllocationRepository = null!;
    private BonusDbContext _dbContext = null!;

    public BonusAllocationRepositoryTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
    }

    [TestInitialize]
    public void Initialize()
    {
        _dbContext = DbContextTestBuilder.CreateContextForSqLite<BonusDbContext>();
        _bonusAllocationRepository = new BonusAllocationRepository(_mapper, _dbContext);
    }

    [TestMethod]
    public async Task InsertAsync_HappyPath()
    {
        //arrange
        var bonusConfiguration = await InitBonusConfiguration();
        var bonusAllocation = new BonusAllocation()
        {
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 9, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 1,
            Status = EBonusAllocationStatus.Allocated
        };


        //act
        await _bonusAllocationRepository.InsertAsync(bonusAllocation, CancellationToken.None);
        var getBonusAllocationsFilteredResult = await _bonusAllocationRepository.GetFilteredAsync(new GetBonusAllocationsFilteredRequest(), CancellationToken.None);
        var allAllocationBundle = getBonusAllocationsFilteredResult.Records;
        


        //assert
        Assert.IsTrue(getBonusAllocationsFilteredResult.IsSuccess);
        Assert.IsTrue(getBonusAllocationsFilteredResult.Records?.Any());
        Assert.AreEqual(1, allAllocationBundle!.Count);
        Assert.AreEqual(null, getBonusAllocationsFilteredResult.TotalRecords);
        Assert.AreEqual(bonusAllocation.BonusConfigurationId, allAllocationBundle[0].BonusAllocation.BonusConfigurationId);
        Assert.AreEqual(bonusAllocation.Revision, allAllocationBundle[0].BonusAllocation.Revision);
        Assert.AreEqual(bonusAllocation.LastUpdateDate, allAllocationBundle[0].BonusAllocation.LastUpdateDate);
        Assert.AreEqual(bonusAllocation.RemainingAmountInUserCurrency, allAllocationBundle[0].BonusAllocation.RemainingAmountInUserCurrency);
        Assert.AreEqual(bonusAllocation.Status, allAllocationBundle[0].BonusAllocation.Status);
        Assert.AreEqual(bonusAllocation.UserRoleId, allAllocationBundle[0].BonusAllocation.UserRoleId);
        Assert.AreEqual(bonusAllocation.ExpiryDate, allAllocationBundle[0].BonusAllocation.ExpiryDate);
        Assert.AreEqual(bonusAllocation.CreationDate, allAllocationBundle[0].BonusAllocation.CreationDate);
        Assert.AreEqual(bonusConfiguration.Revision, allAllocationBundle[0].BonusConfigurationLog.Revision);
        Assert.AreEqual(bonusConfiguration.BonusConfigurationId, allAllocationBundle[0].BonusConfigurationLog.BonusConfigurationId);
    }

    [TestMethod]
    public async Task InsertAsync_LogHappyPath()
    {
        //arrange
        var bonusConfiguration = await InitBonusConfiguration();
        var bonusAllocation = new BonusAllocation()
        {
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 9, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 1,
            Status = EBonusAllocationStatus.Allocated
        };


        //act
        await _bonusAllocationRepository.InsertAsync(bonusAllocation, CancellationToken.None);
        var allAllocationLogs = _dbContext.BonusAllocationsLog.ToList();



        //assert
        Assert.AreEqual(1, allAllocationLogs.Count);
        Assert.AreEqual(bonusAllocation.LastUpdateDate, allAllocationLogs[0].CreationDate);
        Assert.AreEqual(bonusAllocation.RemainingAmountInUserCurrency, allAllocationLogs[0].RemainingAmountInUserCurrency);
        Assert.AreEqual(bonusAllocation.Status, allAllocationLogs[0].Status);
    }

    [TestMethod]
    public async Task UpdateAsync_HappyPath()
    {
        //arrange
        const long triggerId = 12345;
        var bonusConfiguration = await InitBonusConfiguration();
        var cachedBonusAllocation = new BonusAllocation()
        {
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 9, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 1,
            Status = EBonusAllocationStatus.Allocated
        };
        var allocationId = await _bonusAllocationRepository.InsertAsync(cachedBonusAllocation, CancellationToken.None);
        cachedBonusAllocation.BonusAllocationId = allocationId;
        var modifiedAllocation = new BonusAllocation()
        {
            BonusAllocationId = cachedBonusAllocation.BonusAllocationId,
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 10, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 0.5M,
            Status = EBonusAllocationStatus.PartiallyUsed
        };

        //act
        await _bonusAllocationRepository.UpdateByCachedCopyAsync(cachedBonusAllocation, modifiedAllocation, triggerId,
            CancellationToken.None);
        await _bonusAllocationRepository.CompleteAsync(CancellationToken.None);
        var allocations = _dbContext.BonusAllocations.ToList();
        var allAllocationLogs = _dbContext.BonusAllocationsLog.ToList();

        //assert
        Assert.AreEqual(1, allocations.Count);
        Assert.AreEqual(modifiedAllocation.BonusConfigurationId, allocations[0].BonusConfigurationId);
        Assert.AreEqual(modifiedAllocation.Revision, allocations[0].Revision);
        Assert.AreEqual(modifiedAllocation.LastUpdateDate, allocations[0].LastUpdateDate);
        Assert.AreEqual(modifiedAllocation.RemainingAmountInUserCurrency, allocations[0].RemainingAmountInUserCurrency);
        Assert.AreEqual(modifiedAllocation.Status, allocations[0].Status);
        Assert.AreEqual(2, allAllocationLogs.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(DbUpdateConcurrencyException))]
    public async Task UpdateAsync_Concurrency()
    {
        //arrange
        const long triggerId = 12345;
        var bonusConfiguration = await InitBonusConfiguration();
        var cachedBonusAllocation = new BonusAllocation()
        {
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 9, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 1,
            Status = EBonusAllocationStatus.Allocated
        };
        var allocationId = await _bonusAllocationRepository.InsertAsync(cachedBonusAllocation, CancellationToken.None);
        cachedBonusAllocation.BonusAllocationId = allocationId;
        var modifiedAllocation = new BonusAllocation()
        {
            BonusAllocationId = cachedBonusAllocation.BonusAllocationId,
            Revision = bonusConfiguration.Revision,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 1234,
            LastUpdateDate = new DateTime(1999, 9, 8, 9, 10, 9, DateTimeKind.Utc),
            CreationDate = new DateTime(1999, 9, 7, 9, 9, 9, DateTimeKind.Utc),
            RemainingAmountInUserCurrency = 0.5M,
            Status = EBonusAllocationStatus.PartiallyUsed
        };

        //act
        (await _dbContext.BonusAllocations.FindAsync(allocationId))!.LastUpdateDate = new DateTime(1999, 9, 8, 9, 9, 1, DateTimeKind.Utc);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
        await _bonusAllocationRepository.UpdateByCachedCopyAsync(cachedBonusAllocation, modifiedAllocation, triggerId,
            CancellationToken.None);
        await _bonusAllocationRepository.CompleteAsync(CancellationToken.None);
    }

    [TestMethod]
    public async Task GetFilteredAsync_ShouldOrderByBonusCode_WithNullsAndNonNulls()
    {
        // Arrange
        var bonusConfiguration1 = await InitBonusConfiguration(3, null); // No bonus code
        var bonusConfiguration2 = await InitBonusConfiguration(4, "ABC"); // With bonus code
        var bonusAllocations = new[]
        {
            new BonusAllocation
            {
                Revision = bonusConfiguration1.Revision,
                BonusConfigurationId = bonusConfiguration1.BonusConfigurationId,
                ExpiryDate = DateTime.UtcNow,
                UserRoleId = 1,
                LastUpdateDate = DateTime.UtcNow,
                CreationDate = DateTime.UtcNow,
                RemainingAmountInUserCurrency = 1,
                Status = EBonusAllocationStatus.Allocated,
            },
            new BonusAllocation
            {
                Revision = bonusConfiguration2.Revision,
                BonusConfigurationId = bonusConfiguration2.BonusConfigurationId,
                ExpiryDate = DateTime.UtcNow,
                UserRoleId = 2,
                LastUpdateDate = DateTime.UtcNow,
                CreationDate = DateTime.UtcNow,
                RemainingAmountInUserCurrency = 1,
                Status = EBonusAllocationStatus.Allocated,
            }
        };

        // Insert allocations
        foreach (var allocation in bonusAllocations)
            await _bonusAllocationRepository.InsertAsync(allocation, CancellationToken.None);

        // Act
        var result = await _bonusAllocationRepository.GetFilteredAsync(
            new GetBonusAllocationsFilteredRequest
            {
                OrderBy = EGetAllocationsOrderBy.BonusCode,
                IsDescending = false
            },
            CancellationToken.None);

        // Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(2, result.Records.Count);
        // Null BonusCode should come before "ABC" (since nulls become empty string)
        Assert.IsNull(result.Records[0].BonusConfigurationLog.BonusCode);
        Assert.AreEqual("ABC", result.Records[1].BonusConfigurationLog.BonusCode);
    }

    private async Task<BonusConfiguration> InitBonusConfiguration(int bonusConfigurationId = 2, string? bonusCode = null)
    {
        var bonusConfiguration = new BonusConfiguration
        {
            BonusAmountInUsd = 1,
            BonusConfigurationId = bonusConfigurationId,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            Revision = 1,
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit,
            BonusCode = bonusCode
        };
        var bonusConfigurationLog = new BonusConfigurationLog()
        {
            BonusAmountInUsd = 1,
            BonusConfigurationId = bonusConfigurationId,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            Revision = 1,
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit,
            BonusCode = bonusCode
        };
        _dbContext.BonusConfigurations.Add(bonusConfiguration);
        _dbContext.BonusConfigurationsLog.Add(bonusConfigurationLog);
        await _dbContext.SaveChangesAsync();
        return bonusConfiguration;
    }
}