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
    public class SmsViewModel : ObservableObject
    {
        private readonly ISmsService _service;
        public ObservableCollection<SmsMessage> Messages { get; } = new();

        public ICommand RefreshCommand { get; }

        public SmsViewModel(ISmsService service)
        {
            _service = service;
            RefreshCommand = new RelayCommand(Refresh);
            Refresh();
        }

        private void Refresh()
        {
            Messages.Clear();
            foreach (var m in _service.GetHistory()) Messages.Add(m);
        }
    }
}
