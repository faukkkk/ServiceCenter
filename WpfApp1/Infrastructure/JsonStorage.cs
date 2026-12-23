using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ServiceCenter.Models;

namespace ServiceCenter.Infrastructure
{
    public class AppData
    {
        public List<Client> Clients { get; set; } = new();
        public List<Device> Devices { get; set; } = new();
        public List<Master> Masters { get; set; } = new();
        public List<SparePart> SpareParts { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
        public List<SmsMessage> SmsMessages { get; set; } = new();

        public int NextClientId { get; set; } = 1;
        public int NextDeviceId { get; set; } = 1;
        public int NextMasterId { get; set; } = 1;
        public int NextPartId { get; set; } = 1;
        public int NextOrderId { get; set; } = 1;
    }

    public static class JsonStorage
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appdata.json");

        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public static AppData Load()
        {
            if (!File.Exists(FilePath)) return Seed();

            try
            {
                var json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<AppData>(json, Options);
                return data ?? Seed();
            }
            catch
            {
                return Seed();
            }
        }

        public static void Save(AppData data)
        {
            var json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(FilePath, json);
        }

        private static AppData Seed()
        {
            var data = new AppData();

            data.Masters.Add(new Master { Id = data.NextMasterId++, FullName = "Иванов И.И.", Specialization = "Холодильники", Phone = "+79001112233" });
            data.Masters.Add(new Master { Id = data.NextMasterId++, FullName = "Петров П.П.", Specialization = "Стиральные машины", Phone = "+79004445566" });

            data.SpareParts.Add(new SparePart { Id = data.NextPartId++, Name = "Компрессор", Article = "C-100", Quantity = 5, Price = 4500 });
            data.SpareParts.Add(new SparePart { Id = data.NextPartId++, Name = "Термостат", Article = "T-200", Quantity = 10, Price = 1200 });
            data.SpareParts.Add(new SparePart { Id = data.NextPartId++, Name = "Насос сливной", Article = "P-300", Quantity = 3, Price = 2300 });

            var client = new Client { Id = data.NextClientId++, FullName = "Сидоров А.В.", Phone = "+79003334455", Address = "г. Москва, ул. Ленина, 1" };
            data.Clients.Add(client);

            var device = new Device { Id = data.NextDeviceId++, ClientId = client.Id, Type = "Стиральная машина", Model = "Bosch WLG 2426", SerialNumber = "SN-001" };
            data.Devices.Add(device);

            data.Orders.Add(new Order
            {
                Id = data.NextOrderId++,
                DeviceId = device.Id,
                MasterId = data.Masters[0].Id,
                Status = OrderStatus.InProgress,
                Description = "Не сливает воду",
                AcceptedAt = DateTime.Now.AddDays(-2),
                TotalCost = 1000
            });

            Save(data);
            return data;
        }
    }
}