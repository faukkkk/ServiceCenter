using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class SparePartService : ISparePartService
    {
        private readonly AppData _data;
        public SparePartService(AppData data) => _data = data;

        public List<SparePart> GetAll() => _data.SpareParts.ToList();

        public SparePart? GetById(int id) => _data.SpareParts.FirstOrDefault(p => p.Id == id);

        public SparePart Add(SparePart part)
        {
            part.Id = _data.NextPartId++;
            _data.SpareParts.Add(part);
            JsonStorage.Save(_data);
            return part;
        }

        public void Delete(int id)
        {
            _data.SpareParts.RemoveAll(p => p.Id == id);
            JsonStorage.Save(_data);
        }

        public bool DecreaseStock(int id, int qty)
        {
            var p = _data.SpareParts.FirstOrDefault(x => x.Id == id);
            if (p == null || p.Quantity < qty) return false;
            p.Quantity -= qty;
            JsonStorage.Save(_data);
            return true;
        }

        public void IncreaseStock(int id, int qty)
        {
            var p = _data.SpareParts.FirstOrDefault(x => x.Id == id);
            if (p == null) return;
            p.Quantity += qty;
            JsonStorage.Save(_data);
        }
    }
}
