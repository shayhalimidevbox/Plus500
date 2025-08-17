using AutoMapper;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.CfdBonuses;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class CfdBonusInfoServiceTests
{
    private Mock<IIvsMediatorServiceClient> _mediatorClientMock = null!;
    private readonly IMapper _mapper;
    private ICfdBonusInfoService _cfdBonusInfoService = null!;
    
    public CfdBonusInfoServiceTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
    }
    
    [TestInitialize]
    public void Initialize()
    {
        _mediatorClientMock = new Mock<IIvsMediatorServiceClient>();
        _mediatorClientMock.Setup(mock => mock.CfdBonuses)
            .Returns(new Mock<ICfdBonusClient>().Object);
        _cfdBonusInfoService = new CfdBonusInfoService(_mediatorClientMock.Object,
            _mapper,
            NullLogger<CfdBonusInfoService>.Instance);
    }
    
    [TestMethod]
    [DataRow(EProductType.Futures)]
    [DataRow(EProductType.Invest)]
    [DataRow(EProductType.CunninghamClientPortal)]
    public async Task GetCfdBonusEligibilityAsync_ShouldReturnFailureForNonCFDProductType(EProductType product)
    {
        //arrange
        var eligibleForBonusRequest = new GetEligibleForBonusRequest()
        {
            ProductType = product,
        };

        //act
        var result= await _cfdBonusInfoService.GetCfdBonusEligibilityAsync(eligibleForBonusRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("Failed to get bonus eligibility: bonus eligibility can only be checked for productType CFD", result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task GetCfdBonusEligibilityAsync_ShouldReturnSuccessForProductTypeCFD()
    {
        //arrange
        var eligibleForBonusRequest = new GetEligibleForBonusRequest()
        {
            ProductType = EProductType.CFD,
        };
        
        _mediatorClientMock.Setup(mock =>
                mock.CfdBonuses.GetCfdBonusEligibilityAsync(It.IsAny<EligibleForBonusRequestApi>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EligibleForBonusResultApi()
            {
                IsSuccess = true
            });

        //act
        var result= await _cfdBonusInfoService.GetCfdBonusEligibilityAsync(eligibleForBonusRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
    }
}