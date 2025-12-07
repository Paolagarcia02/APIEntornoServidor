using Models;

namespace WorkshopAPI.Repositories
{

    public interface IClientRepository
    {
        Task<List<Client>> GetClientsAsync();
        Task<bool> AddClientAsync(Client client);
        Task<bool> UpdateClientAsync(Client client);
        Task<bool> DeleteAsync(int id);
    }
}