using ServiceCenter.Models;
using Xunit;

namespace ServiceCenter.Tests.Models
{
    public class OrderStatusTests
    {
        [Theory]
        [InlineData(OrderStatus.Accepted, "Принят")]
        [InlineData(OrderStatus.InProgress, "В работе")]
        [InlineData(OrderStatus.WaitingPart, "Ожидает запчасть")]
        [InlineData(OrderStatus.Ready, "Готов")]
        public void ToText_ShouldReturnRussianText(OrderStatus status, string expected)
        {
            Assert.Equal(expected, OrderStatusHelper.ToText(status));
        }
    }
}