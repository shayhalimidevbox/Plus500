using AutoMapper;
using IVS.BonusServices.BonusService.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVS.BonusService.Tests;

[TestClass]
public class MappingProfileTests
{
    [TestMethod]
    public void AutoMapper_Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        config.AssertConfigurationIsValid();
    }
}