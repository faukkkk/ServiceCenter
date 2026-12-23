using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public interface IClientService
    {
        List<Client> GetAll();
        Client Add(Client client);
        void Update(Client client);
        void Delete(int id);
    }
}
