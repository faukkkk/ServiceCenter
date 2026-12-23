using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class SmsService : ISmsService
    {
        private readonly AppData _data;
        public SmsService(AppData data) => _data = data;

        public void Send(string phone, string text)
        {
            _data.SmsMessages.Add(new SmsMessage { Phone = phone, Text = text, SentAt = DateTime.Now });
            JsonStorage.Save(_data);
        }

        public List<SmsMessage> GetHistory() =>
            _data.SmsMessages.OrderByDescending(s => s.SentAt).ToList();
    }
}
