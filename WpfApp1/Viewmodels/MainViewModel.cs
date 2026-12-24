using ServiceCenter.Infrastructure;
using ServiceCenter.Viewmodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public OrdersViewModel Orders { get; }
        public ClientsViewModel Clients { get; }
        public MastersViewModel Masters { get; }
        public WarehouseViewModel Warehouse { get; }
        public SmsViewModel Sms { get; }

        public MainViewModel()
        {
            var data = JsonStorage.Load();

            var clientService = new Services.ClientService(data);
            var masterService = new Services.MasterService(data);
            var sparePartService = new Services.SparePartService(data);
            var orderService = new Services.OrderService(data);
            var smsService = new Services.SmsService(data);
            var printService = new Services.PrintService();

            Orders = new OrdersViewModel(orderService, clientService, masterService, printService, smsService);
            Clients = new ClientsViewModel(clientService);
            Masters = new MastersViewModel(masterService);
            Warehouse = new WarehouseViewModel(sparePartService);
            Sms = new SmsViewModel(smsService);
        }
    }
}