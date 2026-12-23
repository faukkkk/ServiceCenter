using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Models
{
    public enum OrderStatus
    {
        Accepted,      // принят
        InProgress,    // в работе
        WaitingPart,   // ожидает запчасть
        Ready          // готов
    }

    public static class OrderStatusHelper
    {
        public static string ToText(OrderStatus s) => s switch
        {
            OrderStatus.Accepted => "Принят",
            OrderStatus.InProgress => "В работе",
            OrderStatus.WaitingPart => "Ожидает запчасть",
            OrderStatus.Ready => "Готов",
            _ => s.ToString()
        };
    }
}