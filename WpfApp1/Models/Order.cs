using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int DeviceId { get; set; }
        public int MasterId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Accepted;
        public DateTime AcceptedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public string Description { get; set; } = "";
        public decimal TotalCost { get; set; }

        public Dictionary<int, int> PartQuantities { get; set; } = new();
    }
}