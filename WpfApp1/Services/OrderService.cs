using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppData _data;
        public OrderService(AppData data) => _data = data;

        public List<Order> GetAll() => _data.Orders.OrderByDescending(o => o.AcceptedAt).ToList();

        public Order? GetById(int id) => _data.Orders.FirstOrDefault(o => o.Id == id);

        public Order Add(Order order)
        {
            order.Id = _data.NextOrderId++;
            _data.Orders.Add(order);
            JsonStorage.Save(_data);
            return order;
        }

        public void UpdateStatus(int orderId, OrderStatus status)
        {
            var o = _data.Orders.FirstOrDefault(x => x.Id == orderId);
            if (o == null) return;
            o.Status = status;
            if (status == OrderStatus.Ready) o.CompletedAt = DateTime.Now;
            JsonStorage.Save(_data);
        }

        public void Delete(int id)
        {
            _data.Orders.RemoveAll(o => o.Id == id);
            JsonStorage.Save(_data);
        }
    }
}
