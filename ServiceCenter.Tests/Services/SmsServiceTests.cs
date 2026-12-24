using System;
using System.Linq;
using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using Xunit;

namespace ServiceCenter.Tests.Services
{
    public class SmsServiceTests
    {
        [Fact]
        public void Send_ShouldAddMessageToHistory()
        {
            var data = new AppData();
            var service = new SmsService(data);

            service.Send("+79001112233", "Заказ готов");

            var history = service.GetHistory();
            Assert.Single(history);
            Assert.Equal("+79001112233", history[0].Phone);
            Assert.Equal("Заказ готов", history[0].Text);
        }

        [Fact]
        public void GetHistory_ShouldReturnNewestFirst()
        {
            var data = new AppData();
            var service = new SmsService(data);

            service.Send("1", "Первое");
            System.Threading.Thread.Sleep(10);
            service.Send("2", "Второе");

            var history = service.GetHistory();
            Assert.Equal(2, history.Count);
            Assert.Equal("Второе", history[0].Text);
        }

        [Fact]
        public void GetHistory_ShouldReturnEmpty_WhenNoMessages()
        {
            var data = new AppData();
            var service = new SmsService(data);

            Assert.Empty(service.GetHistory());
        }
    }
}