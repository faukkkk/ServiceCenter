using System;
using System.Linq;
using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using Xunit;

namespace ServiceCenter.Tests.Services
{
    public class OrderServiceTests
    {
        [Fact]
        public void Add_ShouldAssignId()
        {
            var data = new AppData();
            var service = new OrderService(data);

            var order = service.Add(new Order
            {
                DeviceId = 1,
                MasterId = 1,
                Description = "Не сливает воду"
            });

            Assert.Equal(1, order.Id);
            Assert.Equal(OrderStatus.Accepted, order.Status);
        }

        [Fact]
        public void UpdateStatus_ToReady_ShouldSetCompletedAt()
        {
            var data = new AppData();
            var service = new OrderService(data);
            var order = service.Add(new Order { DeviceId = 1, MasterId = 1, Description = "Тест" });

            service.UpdateStatus(order.Id, OrderStatus.Ready);

            var updated = service.GetById(order.Id)!;
            Assert.Equal(OrderStatus.Ready, updated.Status);
            Assert.NotNull(updated.CompletedAt);
        }

        [Fact]
        public void UpdateStatus_ToInProgress_ShouldNotSetCompletedAt()
        {
            var data = new AppData();
            var service = new OrderService(data);
            var order = service.Add(new Order { DeviceId = 1, MasterId = 1, Description = "Тест" });

            service.UpdateStatus(order.Id, OrderStatus.InProgress);

            var updated = service.GetById(order.Id)!;
            Assert.Equal(OrderStatus.InProgress, updated.Status);
            Assert.Null(updated.CompletedAt);
        }

        [Fact]
        public void Delete_ShouldRemoveOrder()
        {
            var data = new AppData();
            var service = new OrderService(data);
            var order = service.Add(new Order { DeviceId = 1, MasterId = 1 });

            service.Delete(order.Id);

            Assert.Empty(service.GetAll());
        }
    }
}
