using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class MasterService : IMasterService
    {
        private readonly AppData _data;
        public MasterService(AppData data) => _data = data;

        public List<Master> GetAll() => _data.Masters.ToList();

        public Master Add(Master master)
        {
            master.Id = _data.NextMasterId++;
            _data.Masters.Add(master);
            JsonStorage.Save(_data);
            return master;
        }

        public void Delete(int id)
        {
            _data.Masters.RemoveAll(m => m.Id == id);
            JsonStorage.Save(_data);
        }
    }
}
