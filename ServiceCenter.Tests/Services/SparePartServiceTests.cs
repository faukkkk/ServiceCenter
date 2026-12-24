using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using Xunit;

namespace ServiceCenter.Tests.Services
{
    public class SparePartServiceTests
    {
        [Fact]
        public void Add_ShouldAssignId()
        {
            var data = new AppData();
            var service = new SparePartService(data);

            var part = service.Add(new SparePart { Name = "Компрессор", Article = "C-100", Quantity = 5, Price = 4500 });

            Assert.Equal(1, part.Id);
            Assert.Equal(5, part.Quantity);
        }

        [Fact]
        public void DecreaseStock_ShouldReturnFalse_WhenNotEnough()
        {
            var data = new AppData();
            var service = new SparePartService(data);
            var part = service.Add(new SparePart { Name = "Компрессор", Quantity = 3, Price = 100 });

            var ok = service.DecreaseStock(part.Id, 5);

            Assert.False(ok);
            Assert.Equal(3, service.GetById(part.Id)!.Quantity);
        }

        [Fact]
        public void DecreaseStock_ShouldDecreaseQuantity()
        {
            var data = new AppData();
            var service = new SparePartService(data);
            var part = service.Add(new SparePart { Name = "Компрессор", Quantity = 10, Price = 100 });

            var ok = service.DecreaseStock(part.Id, 4);

            Assert.True(ok);
            Assert.Equal(6, service.GetById(part.Id)!.Quantity);
        }

        [Fact]
        public void IncreaseStock_ShouldIncreaseQuantity()
        {
            var data = new AppData();
            var service = new SparePartService(data);
            var part = service.Add(new SparePart { Name = "Компрессор", Quantity = 2, Price = 100 });

            service.IncreaseStock(part.Id, 5);

            Assert.Equal(7, service.GetById(part.Id)!.Quantity);
        }
    }
}
