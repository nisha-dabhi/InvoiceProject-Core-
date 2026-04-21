using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetClients()
        {
            return await _context.Clients.ToListAsync();
        }

        public Client AddClient(Client client)
        {
            _context.Clients.Add(client);
            _context.SaveChanges();
            return client;
        }

        public Client UpdateClient(int id, Client client)
        {
            var existing = _context.Clients.Find(id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(client);
            _context.SaveChanges();

            return existing;
        }

        public Client GetById(int id)
        {
            return _context.Clients.FirstOrDefault(i => i.Id == id);
        }

        public bool DeleteClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null) return false;

            _context.Clients.Remove(client);
            _context.SaveChanges();

            return true;
        }
    }
}
