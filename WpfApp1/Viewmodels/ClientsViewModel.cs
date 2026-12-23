using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using ServiceCenter.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ServiceCenter.Viewmodels
{
    public class ClientsViewModel : ObservableObject
    {
        private readonly IClientService _service;
        public ObservableCollection<Client> Clients { get; } = new();

        private Client? _selectedClient;
        public Client? SelectedClient { get => _selectedClient; set => SetProperty(ref _selectedClient, value); }

        private string _fullName = "";
        public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }

        private string _phone = "";
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        private string _address = "";
        public string Address { get => _address; set => SetProperty(ref _address, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public ClientsViewModel(IClientService service)
        {
            _service = service;
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete);
            RefreshCommand = new RelayCommand(Refresh);
            Refresh();
        }

        private void Refresh()
        {
            Clients.Clear();
            foreach (var c in _service.GetAll()) Clients.Add(c);
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(FullName)) return;
            _service.Add(new Client { FullName = FullName.Trim(), Phone = Phone.Trim(), Address = Address.Trim() });
            FullName = Phone = Address = "";
            Refresh();
        }

        private void Delete()
        {
            if (SelectedClient == null) return;
            _service.Delete(SelectedClient.Id);
            Refresh();
        }
    }
}
