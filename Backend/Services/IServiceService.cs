using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IServiceService
    {
        Task<List<Service>> GetServicesAsync(string serviceName, double basePrice);
        Task<Service> GetOneServiceAsync(int id);
        
        Task<bool> AddServiceAsync(AddServiceDTO dto);
        Task<bool> UpdateServiceAsync(UpdateServiceDTO dto);
        Task<bool> DeleteServiceAsync(int id);
    }
}