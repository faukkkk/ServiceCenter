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
    public class WarehouseViewModel : ObservableObject
    {
        private readonly ISparePartService _service;
        public ObservableCollection<SparePart> Parts { get; } = new();

        private SparePart? _selectedPart;
        public SparePart? SelectedPart { get => _selectedPart; set => SetProperty(ref _selectedPart, value); }

        private string _name = "";
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _article = "";
        public string Article { get => _article; set => SetProperty(ref _article, value); }

        private int _quantity;
        public int Quantity { get => _quantity; set => SetProperty(ref _quantity, value); }

        private decimal _price;
        public decimal Price { get => _price; set => SetProperty(ref _price, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public WarehouseViewModel(ISparePartService service)
        {
            _service = service;
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete);
            Refresh();
        }

        private void Refresh()
        {
            Parts.Clear();
            foreach (var p in _service.GetAll()) Parts.Add(p);
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            _service.Add(new SparePart { Name = Name.Trim(), Article = Article.Trim(), Quantity = Quantity, Price = Price });
            Name = Article = "";
            Quantity = 0;
            Price = 0;
            Refresh();
        }

        private void Delete()
        {
            if (SelectedPart == null) return;
            _service.Delete(SelectedPart.Id);
            Refresh();
        }
    }
}
