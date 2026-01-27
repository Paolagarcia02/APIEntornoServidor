using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IClientService
    {
        Task<List<Client>> GetClientsAsync(string dni, string firstName);
        Task<Client> GetOneClientAsync(int id);
        Task<bool> AddClientAsync(AddClientDTO dto);
        Task<bool> UpdateClientAsync(UpdateClientDTO dto);
        Task<bool> DeleteClientAsync(int id);
    }
}