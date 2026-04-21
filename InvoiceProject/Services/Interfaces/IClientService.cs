using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IClientService
    {
        Task<List<Client>> GetClients();
        Client AddClient(Client client);
        Client UpdateClient(int id, Client client);
        Client GetById(int id);
        bool DeleteClient(int id);
    }
}
