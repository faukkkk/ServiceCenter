using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ServiceCenter.Viewmodels
{
    public class OrdersViewModel : ObservableObject
    {
        private readonly IOrderService _orders;
        private readonly IClientService _clients;
        private readonly IMasterService _masters;
        private readonly IPrintService _print;
        private readonly ISmsService _sms;

        public ObservableCollection<Order> Orders { get; } = new();
        public ObservableCollection<Client> Clients { get; } = new();
        public ObservableCollection<Master> Masters { get; } = new();

        private Order? _selectedOrder;
        public Order? SelectedOrder { get => _selectedOrder; set => SetProperty(ref _selectedOrder, value); }

        private Client? _newOrderClient;
        public Client? NewOrderClient { get => _newOrderClient; set => SetProperty(ref _newOrderClient, value); }

        private Master? _newOrderMaster;
        public Master? NewOrderMaster { get => _newOrderMaster; set => SetProperty(ref _newOrderMaster, value); }

        private string _newDeviceType = "";
        public string NewDeviceType { get => _newDeviceType; set => SetProperty(ref _newDeviceType, value); }

        private string _newDeviceModel = "";
        public string NewDeviceModel { get => _newDeviceModel; set => SetProperty(ref _newDeviceModel, value); }

        private string _newDeviceSerial = "";
        public string NewDeviceSerial { get => _newDeviceSerial; set => SetProperty(ref _newDeviceSerial, value); }

        private string _newDescription = "";
        public string NewDescription { get => _newDescription; set => SetProperty(ref _newDescription, value); }

        public ICommand AddOrderCommand { get; }
        public ICommand DeleteOrderCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand SetStatusCommand { get; }
        public ICommand PrintReceiptCommand { get; }
        public ICommand PrintActCommand { get; }

        public OrdersViewModel(
            IOrderService orders,
            IClientService clients,
            IMasterService masters,
            IPrintService print,
            ISmsService sms)
        {
            _orders = orders;
            _clients = clients;
            _masters = masters;
            _print = print;
            _sms = sms;

            AddOrderCommand = new RelayCommand(AddOrder);
            DeleteOrderCommand = new RelayCommand(DeleteOrder);
            RefreshCommand = new RelayCommand(Refresh);
            SetStatusCommand = new RelayCommand(SetReady);
            PrintReceiptCommand = new RelayCommand(PrintReceipt);
            PrintActCommand = new RelayCommand(PrintAct);

            Refresh();
        }

        private void Refresh()
        {
            Clients.Clear();
            foreach (var c in _clients.GetAll()) Clients.Add(c);

            Masters.Clear();
            foreach (var m in _masters.GetAll()) Masters.Add(m);

            Orders.Clear();
            foreach (var o in _orders.GetAll()) Orders.Add(o);
        }

        private void AddOrder()
        {
            if (NewOrderClient == null || NewOrderMaster == null || string.IsNullOrWhiteSpace(NewDescription))
            {
                MessageBox.Show("Заполните клиента, мастера и описание неисправности.");
                return;
            }

            var order = new Order
            {
                DeviceId = 0,
                MasterId = NewOrderMaster.Id,
                Status = OrderStatus.Accepted,
                AcceptedAt = DateTime.Now,
                Description = NewDescription.Trim(),
                TotalCost = 1000
            };
            _orders.Add(order);

            NewDeviceType = NewDeviceModel = NewDeviceSerial = NewDescription = "";
            Refresh();
        }

        private void DeleteOrder()
        {
            if (SelectedOrder == null) return;
            _orders.Delete(SelectedOrder.Id);
            Refresh();
        }

        private void SetReady()
        {
            if (SelectedOrder == null) return;
            _orders.UpdateStatus(SelectedOrder.Id, OrderStatus.Ready);

            if (NewOrderClient != null)
            {
                var text = $"Заказ №{SelectedOrder.Id} готов.";
                _sms.Send(NewOrderClient.Phone, text);
                MessageBox.Show($"SMS отправлено на {NewOrderClient.Phone}:\n{text}", "Эмуляция SMS");
            }

            Refresh();
        }

        private void PrintReceipt()
        {
            if (SelectedOrder == null) return;
            _print.PrintReceipt(SelectedOrder);
        }

        private void PrintAct()
        {
            if (SelectedOrder == null) return;
            _print.PrintAct(SelectedOrder);
        }
    }
}
