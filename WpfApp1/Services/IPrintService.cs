using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IPrintService
    {
        void PrintReceipt(Order order);
        void PrintAct(Order order);
    }
}
