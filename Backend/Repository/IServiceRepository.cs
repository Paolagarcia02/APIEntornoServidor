using WorkshopAPI.DTOs;

namespace WorkshopAPI.Repositories
{
    public interface IServiceRepository
    {
        Task<List<GetServiceDTO>> GetServicesAsync();
        Task<GetServiceDTO> GetOneServiceAsync(int id);
        Task<bool> AddServiceAsync(AddServiceDTO dto);
        Task<bool> UpdateServiceAsync(UpdateServiceDTO dto);
        Task<bool> DeleteServiceAsync(int id);
    }
}