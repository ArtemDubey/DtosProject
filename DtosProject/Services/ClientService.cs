using DtosProject.DTOs;
using DtosProject.Models;

namespace DtosProject.Services
{
    public class ClientService
    {
        private static readonly List<Client> _clients = new List<Client>();
        public void AddClient(CreateClientDto dto)
        {
            var newClient = new Client
            {
                Id = _clients.Count + 1,
                FullName = dto.FullName,
                Email = dto.Email,
                age = 0,
                createdAt = DateTime.Now
            };
            _clients.Add(newClient);
        }
        public List<ClientListDto> GetAll()
        {
            return _clients.Select(c => new ClientListDto
            {
                Id = c.Id,
                FullName = c.FullName
            }).ToList();
        }
        public ClientDetailsDto? GetDetails(int id)
        {
            var c = _clients.FirstOrDefault(x => x.Id == id);
            if (c == null) return null;

            return new ClientDetailsDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Age = c.age,
                CreatedAt = c.createdAt
            };
        }
        public void Update(UpdateClientDto dto)
        {
            var client = _clients.FirstOrDefault(x => x.Id == dto.Id);
            if (client != null)
            {
                client.FullName = dto.FullName;
                client.Email = dto.Email;
            }
        }
        public void Delete(int id)
        {
            var client = _clients.FirstOrDefault(x => x.Id == id);
            if (client != null)
            {
                _clients.Remove(client);
            }
        }
    }
}