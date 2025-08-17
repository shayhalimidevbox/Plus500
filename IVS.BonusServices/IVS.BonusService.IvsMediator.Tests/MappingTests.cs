using IVS.BonusServices.IvsMediator.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVS.BonusService.IvsMediator.Tests
{
    [TestClass]
    public class MappingTests
    {
        [TestMethod]
        public void CheckMappings()
        {
            var mapper = ApiMapper.GetMapper();
            mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }
    }
}