using Models;

namespace WorkshopAPI.Services
{

    public interface IClientServices
    {
        Task<List<Client>> GetClientsAsync(int idClient, string dni);
        public Task<Client> GetOneClientAsync(int id);
        Task<bool> AddClientAsync(Client client);
        Task<bool> UpdateClientAsync(Client client);
        Task<bool> DeleteAsync(int id);
    }
}