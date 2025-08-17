using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVS.BonusService.Tests.Repositories;

[TestClass]
public class BonusConfigurationRepositoryTests
{
    private BonusDbContext _dbContext = null!;
    private BonusConfigurationRepository _bonusConfigurationRepository = null!;
    private readonly Mapper _mapper;

    public BonusConfigurationRepositoryTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
    }

    [TestInitialize]
    public void Initialize()
    {
        _dbContext = DbContextTestBuilder.CreateContextForSqLite<BonusDbContext>();
        _bonusConfigurationRepository = new BonusConfigurationRepository(_mapper, _dbContext);
    }

    [TestMethod]
    public async Task InsertAsync_HappyPath()
    {
        //arrange
        var bonusConfiguration = new BonusConfiguration()
        {
            BonusAmountInUsd = 1,
            BonusConfigurationId = 2,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            Revision = 1,
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit
        };

        //act
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, CancellationToken.None);
        _dbContext.ChangeTracker.Clear();

        //assert
        var retrievedBonusConfigurations = await _bonusConfigurationRepository.GetByIdAsync(bonusConfiguration.BonusConfigurationId, CancellationToken.None);
        Assert.AreEqual(retrievedBonusConfigurations!.Name, bonusConfiguration.Name);
        Assert.AreEqual(retrievedBonusConfigurations.BonusConfigurationId, bonusConfiguration.BonusConfigurationId);
        Assert.AreEqual(retrievedBonusConfigurations.Revision, bonusConfiguration.Revision);
        Assert.AreEqual(retrievedBonusConfigurations.CreationDate, bonusConfiguration.CreationDate);
        Assert.AreEqual(retrievedBonusConfigurations.ModifiedDate, bonusConfiguration.ModifiedDate);
        Assert.AreEqual(retrievedBonusConfigurations.EventType, bonusConfiguration.EventType);
        Assert.AreEqual(retrievedBonusConfigurations.BonusAmountInUsd, bonusConfiguration.BonusAmountInUsd);
        Assert.AreEqual(retrievedBonusConfigurations.MinDepositAmountInUsd, bonusConfiguration.MinDepositAmountInUsd);
        Assert.AreEqual(retrievedBonusConfigurations.TimeToLiveDays, bonusConfiguration.TimeToLiveDays);
        Assert.AreEqual(retrievedBonusConfigurations.BonusType, bonusConfiguration.BonusType);
    }

    [TestMethod]
    [ExpectedException(typeof(DbUpdateException))]
    public async Task InsertAsync_Duplicate()
    {
        //arrange
        var bonusConfiguration = new BonusConfiguration()
        {
            BonusAmountInUsd = 1,
            BonusConfigurationId = 2,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            Revision = 1,
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit
        };

        //act
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, CancellationToken.None);
        _dbContext.ChangeTracker.Clear();
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, CancellationToken.None);
    }

    [TestMethod]
    public async Task UpdateAsync_HappyPath()
    {
        //arrange
        var bonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 1,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit,
        };

        var updateConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 2,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 11, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 51,
            Name = "BonusConfigTest2",
            TimeToLiveDays = 86,
            BonusType = EBonusType.CommissionCredit,
        };

        //act
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, CancellationToken.None);
        

        await _bonusConfigurationRepository.UpdateAsync(bonusConfiguration, updateConfiguration, CancellationToken.None);

        //assert
        var retrievedBonusConfigurations = await _bonusConfigurationRepository.GetByIdAsync(updateConfiguration.BonusConfigurationId, CancellationToken.None);
        Assert.AreEqual(retrievedBonusConfigurations!.Name, updateConfiguration.Name);
        Assert.AreEqual(retrievedBonusConfigurations.BonusConfigurationId, updateConfiguration.BonusConfigurationId);
        Assert.AreEqual(retrievedBonusConfigurations.Revision, updateConfiguration.Revision);
        Assert.AreEqual(retrievedBonusConfigurations.CreationDate, updateConfiguration.CreationDate);
        Assert.AreEqual(retrievedBonusConfigurations.ModifiedDate, updateConfiguration.ModifiedDate);
        Assert.AreEqual(retrievedBonusConfigurations.EventType, updateConfiguration.EventType);
        Assert.AreEqual(retrievedBonusConfigurations.BonusAmountInUsd, updateConfiguration.BonusAmountInUsd);
        Assert.AreEqual(retrievedBonusConfigurations.MinDepositAmountInUsd, updateConfiguration.MinDepositAmountInUsd);
        Assert.AreEqual(retrievedBonusConfigurations.TimeToLiveDays, updateConfiguration.TimeToLiveDays);
        Assert.AreEqual(retrievedBonusConfigurations.BonusType, updateConfiguration.BonusType);
    }

    [TestMethod]
    [ExpectedException(typeof(DbUpdateConcurrencyException))]
    public async Task UpdateAsync_ConcurrencyException()
    {
        //arrange
        var bonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 1,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 50,
            Name = "BonusConfigTest",
            TimeToLiveDays = 85,
            BonusType = EBonusType.CommissionCredit,
        };

        var updateConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 2,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            ModifiedDate = new DateTime(1999, 9, 9, 9, 9, 11, DateTimeKind.Utc),
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 51,
            Name = "BonusConfigTest2",
            TimeToLiveDays = 86,
            BonusType = EBonusType.CommissionCredit,
        };

        //act
        await _bonusConfigurationRepository.InsertAsync(bonusConfiguration, CancellationToken.None);
        bonusConfiguration.Revision = 0;
        await _bonusConfigurationRepository.UpdateAsync(bonusConfiguration, updateConfiguration, CancellationToken.None);
    }

    [TestMethod]
    public async Task GetMaxBonusConfigurationIdAsync_Empty()
    {
        //act
        var result = await _bonusConfigurationRepository.GetMaxBonusConfigurationIdAsync(CancellationToken.None);

        //assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetMaxBonusConfigurationIdAsync_RowExists()
    {
        //arrange
        var bc1 = new BonusConfiguration()
        {
            BonusConfigurationId = 1,
            Name = "n1"
        };
        var bc2 = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            Name = "n2"
        };
        await _bonusConfigurationRepository.InsertAsync(bc1, CancellationToken.None);
        await _bonusConfigurationRepository.InsertAsync(bc2, CancellationToken.None);

        //act
        var result = await _bonusConfigurationRepository.GetMaxBonusConfigurationIdAsync(CancellationToken.None);

        //assert
        Assert.AreEqual(bc2.BonusConfigurationId, result!.Value);
    }

    [TestMethod]
    public async Task GetFilteredAsync_HappyPath()
    {
        //arrange
        var bc1 = new BonusConfiguration()
        {
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            Name = "n1"
        };
        await _bonusConfigurationRepository.InsertAsync(bc1, CancellationToken.None);

        //act
        var result = await _bonusConfigurationRepository.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest(), CancellationToken.None);

        //assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(EBonusEventType.InitialDeposit, result[0].EventType);
        Assert.AreEqual(true, result[0].IsEnabled);
    }

    [TestMethod]
    public async Task GetFilteredAsync_IsEnabledFiltered()
    {
        //arrange
        var bcEnabled = new BonusConfiguration()
        {
            BonusConfigurationId = 0,
            IsEnabled = true,
            Name = "n1"
        };
        var bcDisabled = new BonusConfiguration()
        {
            BonusConfigurationId = 2,
            IsEnabled = false,
            Name = "n1"
        };
        await _bonusConfigurationRepository.InsertAsync(bcEnabled, CancellationToken.None);
        await _bonusConfigurationRepository.InsertAsync(bcDisabled, CancellationToken.None);

        //act
        var result = await _bonusConfigurationRepository.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest()
        {
            IsEnabled = true
        }, CancellationToken.None);

        //assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(bcEnabled.BonusConfigurationId, result[0].BonusConfigurationId);
        Assert.AreEqual(true, result[0].IsEnabled);
    }

    [TestMethod]
    public async Task GetFilteredAsync_EventType()
    {
        //arrange
        var bcType = new BonusConfiguration()
        {
            BonusConfigurationId = 0,
            Name = "n1",
            EventType = EBonusEventType.InitialDeposit
        };
        await _bonusConfigurationRepository.InsertAsync(bcType, CancellationToken.None);

        //act
        var result = await _bonusConfigurationRepository.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest()
        {
            EventType = new []{ EBonusEventType.InitialDeposit }
        }, CancellationToken.None);

        //assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(bcType.BonusConfigurationId, result[0].BonusConfigurationId);
    }

    [TestMethod]
    public async Task GetFilteredAsync_NoMatch()
    {
        //arrange
        var bcType = new BonusConfiguration()
        {
            BonusConfigurationId = 0,
            Name = "n1",
            IsEnabled = true
        };
        await _bonusConfigurationRepository.InsertAsync(bcType, CancellationToken.None);

        //act
        var result = await _bonusConfigurationRepository.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest()
        {
            IsEnabled = false
        }, CancellationToken.None);

        //assert
        Assert.AreEqual(0, result.Count);
    }
}