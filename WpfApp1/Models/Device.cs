using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Models
{
    public class Device
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Type { get; set; } = "";
        public string Model { get; set; } = "";
        public string SerialNumber { get; set; } = "";
    }
}