using IVS.BonusServices.IvsMediator.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Threading.Tasks;
using System.Threading;
using IVS.BonusServices.IvsMediator.Models.Notifications;
using IVS.NotificationService.Client.SDK.Entities;

namespace IVS.BonusService.IvsMediator.Tests.Services
{
    [TestClass]
    public class NotificationProcessorTests
    {
        private Mock<IBonusNotificationApiBuilder> _bonusNotificationApiBuilderMock;
        private Mock<IIvsNotificationServiceClient> _ivsNotificationServiceClientMock;
        private NotificationProcessor _processor;

        [TestInitialize]
        public void Initialize()
        {
            _bonusNotificationApiBuilderMock = new Mock<IBonusNotificationApiBuilder>();
            _ivsNotificationServiceClientMock = new Mock<IIvsNotificationServiceClient>();
            _processor = new NotificationProcessor(_bonusNotificationApiBuilderMock.Object, _ivsNotificationServiceClientMock.Object);
        }


        [TestMethod]
        public async Task SendBonusExpiryNotificationAsync_HappyPath()
        {
            //arrange
            const long userRoleId = 1;
            const int userId = 2;

            _bonusNotificationApiBuilderMock
                .Setup(comp => comp.BuildBonusExpiryNotification(It.IsAny<SendExpiryNotificationRequest>()))
                .Returns(new CompositeNotificationApi { Notification = new NotificationApi { UserId = userId } });

            //act
            await _processor.SendBonusExpiryNotificationAsync(
                    new SendExpiryNotificationRequest()
                    {
                        UserRoleNotificationInfo = new UserRoleNotificationInfo()
                        {
                            UserRoleId = userRoleId
                        }
                    }, new CancellationToken());

            //assert

            _ivsNotificationServiceClientMock.Verify(comp =>
                comp.CreateAsync(It.Is<CompositeNotificationApi>(ivsNotification =>
                    ivsNotification.Notification.UserId == userId)), Times.Once);
        }

        [TestMethod]
        public async Task SendBonusAllocationNotificationAsync_HappyPath()
        {
            //arrange
            const long userRoleId = 1;
            const int userId = 2;

            _bonusNotificationApiBuilderMock
                .Setup(comp => comp.BuildBonusAllocationNotification(It.IsAny<SendAllocationNotificationRequest>()))
                .Returns(new CompositeNotificationApi { Notification = new NotificationApi { UserId = userId } });

            //act
            await _processor.SendBonusAllocationNotificationAsync(
                new SendAllocationNotificationRequest()
                {
                    UserRoleNotificationInfo = new UserRoleNotificationInfo()
                    {
                        UserRoleId = userRoleId
                    }
                }, new CancellationToken());

            //assert

            _ivsNotificationServiceClientMock.Verify(comp =>
                comp.CreateAsync(It.Is<CompositeNotificationApi>(ivsNotification =>
                    ivsNotification.Notification.UserId == userId)), Times.Once);
        }
    }
}
