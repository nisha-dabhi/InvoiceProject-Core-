using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;

        public ClientService(IClientRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Client>> GetClients()
        {
            return await _repo.GetClients();
        }

        public Client AddClient(Client client)
        {
            return _repo.AddClient(client);
        }

        public Client UpdateClient(int id, Client client)
        {
            return _repo.UpdateClient(id, client);
        }

        public Client GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteClient(int id)
        {
            return _repo.DeleteClient(id);
        }
    }
}
