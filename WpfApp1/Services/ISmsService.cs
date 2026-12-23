using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface ISmsService
    {
        void Send(string phone, string text);
        List<SmsMessage> GetHistory();
    }
}
