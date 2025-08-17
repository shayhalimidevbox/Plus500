using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Clients;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services
{
    [TestClass]
    public class NotificationProcessorTests
    {
        private Mock<IIvsMediatorServiceClient> _mediatorClientMock = null!;
        private Mock<IIvsUserManagementClient> _userManagementClientMock = null!;
        private Mock<IOptions<BonusServiceConfiguration>> _bonusServiceConfigurationOptions = null!;
        private NotificationProcessor _notificationProcessor = null!;

        [TestInitialize]
        public void Initialize()
        {
            _mediatorClientMock = new Mock<IIvsMediatorServiceClient>();
            _mediatorClientMock.Setup(mock => mock.Notifications)
                .Returns(new Mock<INotificationsClient>().Object);
            _userManagementClientMock = new Mock<IIvsUserManagementClient>();
            _bonusServiceConfigurationOptions = new Mock<IOptions<BonusServiceConfiguration>>();
            _notificationProcessor = new NotificationProcessor(_mediatorClientMock.Object,
                _userManagementClientMock.Object,
                NullLogger<NotificationProcessor>.Instance,
                _bonusServiceConfigurationOptions.Object);
        }

        [TestMethod]
        public async Task SendBonusAllocationNotificationAsync_HappyPath()
        {
            //arrange
            var bonusAllocation = new BonusAllocation()
            {
                UserRoleId = 1,
                RemainingAmountInUserCurrency = 2,
                BonusAllocationId = 3,
                Revision = 4,
                Status = EBonusAllocationStatus.Allocated,
                LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
                BonusConfigurationId = 5,
                BonusAmountInUserCurrency = 6,
                CreationDate = new DateTime(1999, 9, 9, 9, 9, 8, DateTimeKind.Utc),
                ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 7, DateTimeKind.Utc)
            };
            var userRoleInfo = new IvsUserRoleInfo()
            {
                FirstName = "a",
                LanguageCode = "b",
                ProductType = EProductType.Futures,
                TimeZone = "c",
                UserId = 7
            };
            _userManagementClientMock.Setup(mock =>
                    mock.GetUserRoleInfoAsync((int)bonusAllocation.UserRoleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new IvsUserRoleInfoResult()
                {
                    IsSuccess = true,
                    Content = userRoleInfo
                });
            _mediatorClientMock.Setup(mock =>
                    mock.Notifications.SendBonusAllocationNotificationAsync(
                        It.IsAny<SendAllocationNotificationRequestApi>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendNotificationResponseApi()
                {
                    IsSuccess = true
                });

            //act
            await _notificationProcessor.SendBonusAllocationNotificationAsync(bonusAllocation, EBonusType.CommissionCredit, EBonusEventType.InitialDeposit, CancellationToken.None);

            //assert
            _mediatorClientMock.Verify(mock => mock.Notifications.SendBonusAllocationNotificationAsync(It.Is<SendAllocationNotificationRequestApi>(request =>
                request.BonusAmountInUserCurrency == bonusAllocation.BonusAmountInUserCurrency &&
                request.UserRoleNotificationInfo.CultureInfoName == userRoleInfo.LanguageCode &&
                request.ExpiryDate == bonusAllocation.ExpiryDate &&
                request.UserRoleNotificationInfo.FirstName == userRoleInfo.FirstName &&
                request.UserRoleNotificationInfo.ProductType == userRoleInfo.ProductType &&
                request.UserRoleNotificationInfo.UserId == userRoleInfo.UserId &&
                request.UserRoleNotificationInfo.UserRoleId == bonusAllocation.UserRoleId &&
                request.UserRoleNotificationInfo.UserTimeZone == userRoleInfo.TimeZone), It.IsAny<CancellationToken>()), Times.Once);
        }

        [TestMethod]
        public async Task SendBonusAllocationNotificationAsync_GetUserRoleInfoFail()
        {
            //arrange
            var bonusAllocation = new BonusAllocation()
            {
                UserRoleId = 1
            };
            _userManagementClientMock.Setup(mock =>
                    mock.GetUserRoleInfoAsync((int)bonusAllocation.UserRoleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new IvsUserRoleInfoResult()
                {
                    IsSuccess = false,
                    Content = null
                });
            _mediatorClientMock.Setup(mock =>
                    mock.Notifications.SendBonusAllocationNotificationAsync(
                        It.IsAny<SendAllocationNotificationRequestApi>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendNotificationResponseApi()
                {
                    IsSuccess = true
                });

            //act
            await _notificationProcessor.SendBonusAllocationNotificationAsync(bonusAllocation, EBonusType.CommissionCredit, EBonusEventType.InitialDeposit, CancellationToken.None);

            //assert
            _mediatorClientMock.Verify(mock => mock.Notifications.SendBonusAllocationNotificationAsync(It.IsAny<SendAllocationNotificationRequestApi>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [TestMethod]
        public async Task SendBonusExpiryNotificationAsync_HappyPath()
        {
            //arrange
            var bonusAllocation = new BonusAllocation()
            {
                UserRoleId = 1,
                RemainingAmountInUserCurrency = 2,
                BonusAllocationId = 3,
                Revision = 4,
                Status = EBonusAllocationStatus.Allocated,
                LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
                BonusConfigurationId = 5,
                BonusAmountInUserCurrency = 6,
                CreationDate = new DateTime(1999, 9, 9, 9, 9, 8, DateTimeKind.Utc),
                ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 7, DateTimeKind.Utc)
            };
            var userRoleInfo = new IvsUserRoleInfo()
            {
                FirstName = "a",
                LanguageCode = "b",
                ProductType = EProductType.Futures,
                TimeZone = "c",
                UserId = 7
            };
            _userManagementClientMock.Setup(mock =>
                    mock.GetUserRoleInfoAsync((int)bonusAllocation.UserRoleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new IvsUserRoleInfoResult()
                {
                    IsSuccess = true,
                    Content = userRoleInfo
                });
            _mediatorClientMock.Setup(mock =>
                    mock.Notifications.SendBonusExpiryNotificationAsync(
                        It.IsAny<SendExpiryNotificationRequestApi>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendNotificationResponseApi()
                {
                    IsSuccess = true
                });

            //act
            await _notificationProcessor.SendBonusExpiryNotificationAsync(bonusAllocation, EBonusEventType.InitialDeposit, CancellationToken.None);

            //assert
            _mediatorClientMock.Verify(mock => mock.Notifications.SendBonusExpiryNotificationAsync(It.Is<SendExpiryNotificationRequestApi>(request =>
                request.CreationDate == bonusAllocation.CreationDate &&
                request.UserRoleNotificationInfo.CultureInfoName == userRoleInfo.LanguageCode &&
                request.UserRoleNotificationInfo.FirstName == userRoleInfo.FirstName &&
                request.UserRoleNotificationInfo.ProductType == userRoleInfo.ProductType &&
                request.UserRoleNotificationInfo.UserId == userRoleInfo.UserId &&
                request.UserRoleNotificationInfo.UserRoleId == bonusAllocation.UserRoleId &&
                request.UserRoleNotificationInfo.UserTimeZone == userRoleInfo.TimeZone &&
                request.RemainingAmountInUserCurrency == bonusAllocation.RemainingAmountInUserCurrency), It.IsAny<CancellationToken>()), Times.Once);
        }

        [TestMethod]
        public async Task SendBonusExpiryNotificationAsync_GetUserRoleInfoFail()
        {
            //arrange
            var bonusAllocation = new BonusAllocation()
            {
                UserRoleId = 1
            };
            _userManagementClientMock.Setup(mock =>
                    mock.GetUserRoleInfoAsync((int)bonusAllocation.UserRoleId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new IvsUserRoleInfoResult()
                {
                    IsSuccess = false,
                    Content = null
                });
            _mediatorClientMock.Setup(mock =>
                    mock.Notifications.SendBonusExpiryNotificationAsync(
                        It.IsAny<SendExpiryNotificationRequestApi>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendNotificationResponseApi()
                {
                    IsSuccess = true
                });

            //act
            await _notificationProcessor.SendBonusExpiryNotificationAsync(bonusAllocation, EBonusEventType.InitialDeposit, CancellationToken.None);

            //assert
            _mediatorClientMock.Verify(mock => mock.Notifications.SendBonusAllocationNotificationAsync(It.IsAny<SendAllocationNotificationRequestApi>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
