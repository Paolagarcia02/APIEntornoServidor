using Models;

namespace WorkshopAPI.Services
{

    public interface IServiceServices
    {
        Task<List<Service>> GetServicesAsync(int idService, string dni);
        public Task<Service> GetOneServiceAsync(int id);
        Task<bool> AddServiceAsync(Service service);
        Task<bool> UpdateServiceAsync(Service service);
        Task<bool> DeleteAsync(int id);
    }
}