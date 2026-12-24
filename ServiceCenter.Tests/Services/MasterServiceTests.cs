using System.Linq;
using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using Xunit;

namespace ServiceCenter.Tests.Services
{
    public class MasterServiceTests
    {
        [Fact]
        public void Add_ShouldAssignId()
        {
            var data = new AppData();
            var service = new MasterService(data);

            var master = service.Add(new Master { FullName = "Петров П.П.", Specialization = "Холодильники", Phone = "+79004445566" });

            Assert.Equal(1, master.Id);
            Assert.Equal(2, data.NextMasterId);
        }

        [Fact]
        public void Delete_ShouldRemoveMaster()
        {
            var data = new AppData();
            var service = new MasterService(data);
            var master = service.Add(new Master { FullName = "Мастер" });

            service.Delete(master.Id);

            Assert.Empty(service.GetAll());
        }
    }
}