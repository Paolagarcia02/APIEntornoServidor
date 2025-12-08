using WorkshopAPI.models;

namespace WorkshopAPI.Repositories
{
    public interface IServiceRepository
    {
        public Task<List<Service>> GetServicesAsync();
        public Task<bool> AddServiceAsync(Service service);
        public Task<bool> UpdateServiceAsync(Service service);
        public Task<bool> DeleteServiceAsync(int Id);
    }
}