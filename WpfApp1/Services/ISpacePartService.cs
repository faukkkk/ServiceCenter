using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface ISparePartService
    {
        List<SparePart> GetAll();
        SparePart? GetById(int id);
        SparePart Add(SparePart part);
        void Delete(int id);
        bool DecreaseStock(int id, int qty);
        void IncreaseStock(int id, int qty);
    }
}
