using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.DTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClientResponseDTO>> GetClients()
        {
            var data = await _context.Clients.ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public ClientRequestDTO AddClient(ClientRequestDTO client)
        {
            var entity = MapToEntity(client);
            _context.Clients.Add(entity);
            _context.SaveChanges();
            return MapToRequest(entity);
        }

        public ClientRequestDTO UpdateClient(int id, ClientRequestDTO client)
        {
            var existing = _context.Clients.Find(id);
            if (existing == null) return null;
            var entity = MapToEntity(client);
            entity.Id = id;
            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.SaveChanges();
            return MapToRequest(existing);
        }

        public ClientResponseDTO GetById(int id)
        {
            var data = _context.Clients.FirstOrDefault(i => i.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public bool DeleteClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null) return false;
            _context.Clients.Remove(client);
            _context.SaveChanges();
            return true;
        }

        private Client MapToEntity(ClientRequestDTO dto)
        {
            return new Client
            {
                ClientName = dto.ClientName,
                BillTo = dto.BillTo,
                Phone = dto.Phone,
                Mobile = dto.Mobile,
                Email = dto.Email,
                Address = dto.Address,
                CompId = dto.CompId
            };
        }

        private ClientResponseDTO MapToResponse(Client entity)
        {
            return new ClientResponseDTO
            {
                Id = entity.Id,
                ClientName = entity.ClientName,
                BillTo = entity.BillTo,
                Phone = entity.Phone,
                Mobile = entity.Mobile,
                Email = entity.Email,
                Address = entity.Address,
                CompId = entity.CompId
            };
        }

        private ClientRequestDTO MapToRequest(Client entity)
        {
            return new ClientRequestDTO
            {
                ClientName = entity.ClientName,
                BillTo = entity.BillTo,
                Phone = entity.Phone,
                Mobile = entity.Mobile,
                Email = entity.Email,
                Address = entity.Address,
                CompId = entity.CompId
            };
        }
    }
}