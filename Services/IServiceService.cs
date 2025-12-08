using Models;

namespace WorkshopAPI.Services
{

    public interface IServiceServices
    {
        Task<List<Service>> GetServicesAsync(int idService, string dni);
        Task<bool> AddServiceAsync(Service service);
        Task<bool> UpdateServiceAsync(Service service);
        Task<bool> DeleteAsync(int id);
    }
}