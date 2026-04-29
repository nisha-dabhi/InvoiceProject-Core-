using Common.DTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IClientRepository
    {
        Task<List<ClientResponseDTO>> GetClients();
        ClientRequestDTO AddClient(ClientRequestDTO client);
        ClientRequestDTO UpdateClient(int id, ClientRequestDTO client);
        ClientResponseDTO GetById(int id);
    bool DeleteClient(int id);
    }
}
