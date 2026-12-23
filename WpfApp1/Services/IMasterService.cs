using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IMasterService
    {
        List<Master> GetAll();
        Master Add(Master master);
        void Delete(int id);
    }
}
