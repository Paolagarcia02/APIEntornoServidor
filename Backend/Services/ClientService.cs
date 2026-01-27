using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<List<Client>> GetClientsAsync(string dni, string firstName)
        {
            List<GetClientDTO> dtos = await _clientRepository.GetClientsAsync();
            List<Client> clients = new List<Client>();

            foreach (var dto in dtos)
            {
                clients.Add(new Client
                {
                    Id = dto.Id,
                    DNI = dto.DNI,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Telephone = dto.Telephone,
                    Email = dto.Email,
                    IsCompany = dto.IsCompany
                });
            }

            if (!string.IsNullOrEmpty(dni))
            {
                clients = clients.FindAll(c => c.DNI.Contains(dni));
            }
            if (!string.IsNullOrEmpty(firstName))
            {
                clients = clients.FindAll(c => c.FirstName.Contains(firstName));
            }
            return clients;
        }

        public async Task<Client> GetOneClientAsync(int id)
        {
            GetClientDTO dto = await _clientRepository.GetOneClientAsync(id);
            if (dto == null) return null;

            return new Client
            {
                Id = dto.Id,
                DNI = dto.DNI,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Telephone = dto.Telephone,
                Email = dto.Email,
                IsCompany = dto.IsCompany
            };
        }

        public async Task<bool> AddClientAsync(AddClientDTO dto)
        {
            return await _clientRepository.AddClientAsync(dto);
        }

        public async Task<bool> UpdateClientAsync(UpdateClientDTO dto)
        {
            return await _clientRepository.UpdateClientAsync(dto);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            return await _clientRepository.DeleteClientAsync(id);
        }
    }
}