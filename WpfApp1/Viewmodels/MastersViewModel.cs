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
    public class MastersViewModel : ObservableObject
    {
        private readonly IMasterService _service;
        public ObservableCollection<Master> Masters { get; } = new();

        private Master? _selectedMaster;
        public Master? SelectedMaster { get => _selectedMaster; set => SetProperty(ref _selectedMaster, value); }

        private string _fullName = "";
        public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }

        private string _specialization = "";
        public string Specialization { get => _specialization; set => SetProperty(ref _specialization, value); }

        private string _phone = "";
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MastersViewModel(IMasterService service)
        {
            _service = service;
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete);
            Refresh();
        }

        private void Refresh()
        {
            Masters.Clear();
            foreach (var m in _service.GetAll()) Masters.Add(m);
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(FullName)) return;
            _service.Add(new Master { FullName = FullName.Trim(), Specialization = Specialization.Trim(), Phone = Phone.Trim() });
            FullName = Specialization = Phone = "";
            Refresh();
        }

        private void Delete()
        {
            if (SelectedMaster == null) return;
            _service.Delete(SelectedMaster.Id);
            Refresh();
        }
    }
}
