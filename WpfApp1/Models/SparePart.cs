using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Models
{
    public class SparePart
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Article { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
