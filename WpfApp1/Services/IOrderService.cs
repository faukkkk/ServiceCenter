using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IOrderService
    {
        List<Order> GetAll();
        Order? GetById(int id);
        Order Add(Order order);
        void UpdateStatus(int orderId, OrderStatus status);
        void Delete(int id);
    }
}
