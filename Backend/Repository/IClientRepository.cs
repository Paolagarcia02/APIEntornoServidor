using WorkshopAPI.DTOs;

namespace WorkshopAPI.Repositories
{
    public interface IClientRepository
    {
        Task<List<GetClientDTO>> GetClientsAsync();
        Task<GetClientDTO> GetOneClientAsync(int id);
        Task<bool> AddClientAsync(AddClientDTO dto);
        Task<bool> UpdateClientAsync(UpdateClientDTO dto);
        Task<bool> DeleteClientAsync(int id);
    }
}