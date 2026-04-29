using Common.DTO;
using Common.ResponseDTO;
using Database.Models;
using Interfaces.Repositories;
using Interfaces.Services;

namespace Business.Service
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;

        public ClientService(IClientRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ClientResponseDTO>> GetClients()
        {
            return await _repo.GetClients();
        }
      
        public ClientRequestDTO AddClient(ClientRequestDTO client)
        {
            return _repo.AddClient(client);
        }

        public ClientRequestDTO UpdateClient(int id, ClientRequestDTO client)
        {
            return _repo.UpdateClient(id, client);
        }

        public ClientResponseDTO GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteClient(int id)
        {
            return _repo.DeleteClient(id);
        }
    }
}
