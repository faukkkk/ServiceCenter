using ServiceCenter.Infrastructure;
using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    public class ClientService : IClientService
    {
        private readonly AppData _data;
        public ClientService(AppData data) => _data = data;

        public List<Client> GetAll() => _data.Clients.ToList();

        public Client Add(Client client)
        {
            client.Id = _data.NextClientId++;
            _data.Clients.Add(client);
            JsonStorage.Save(_data);
            return client;
        }

        public void Update(Client client)
        {
            var e = _data.Clients.FirstOrDefault(c => c.Id == client.Id);
            if (e == null) return;
            e.FullName = client.FullName;
            e.Phone = client.Phone;
            e.Address = client.Address;
            JsonStorage.Save(_data);
        }

        public void Delete(int id)
        {
            _data.Clients.RemoveAll(c => c.Id == id);
            JsonStorage.Save(_data);
        }
    }
}
