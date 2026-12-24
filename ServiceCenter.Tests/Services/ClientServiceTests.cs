using System.Linq;
using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using Xunit;

namespace ServiceCenter.Tests.Services
{
    public class ClientServiceTests
    {
        private AppData CreateData() => new AppData();

        [Fact]
        public void Add_ShouldAssignIdAndIncreaseNextId()
        {
            var data = CreateData();
            var service = new ClientService(data);

            var client = service.Add(new Client { FullName = "Иванов И.И.", Phone = "+79001112233", Address = "Москва" });

            Assert.Equal(1, client.Id);
            Assert.Equal(2, data.NextClientId);
            Assert.Single(service.GetAll());
        }

        [Fact]
        public void Update_ShouldChangeFields()
        {
            var data = CreateData();
            var service = new ClientService(data);
            var client = service.Add(new Client { FullName = "Старое", Phone = "1", Address = "A" });

            client.FullName = "Новое";
            client.Phone = "2";
            client.Address = "B";
            service.Update(client);

            var updated = service.GetAll().First(c => c.Id == client.Id);
            Assert.Equal("Новое", updated.FullName);
            Assert.Equal("2", updated.Phone);
            Assert.Equal("B", updated.Address);
        }

        [Fact]
        public void Delete_ShouldRemoveClient()
        {
            var data = CreateData();
            var service = new ClientService(data);
            var client = service.Add(new Client { FullName = "Клиент" });

            service.Delete(client.Id);

            Assert.Empty(service.GetAll());
        }

        [Fact]
        public void GetAll_ShouldReturnEmpty_WhenNoClients()
        {
            var data = CreateData();
            var service = new ClientService(data);

            Assert.Empty(service.GetAll());
        }
    }
}
