using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{

    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<List<Service>> GetServicesAsync()
        {
            List<Service> services = await _serviceRepository.GetServiceAsync();
            if (IdService > 0)
            {
                services = services.FindAll(service => service.Id == IdService);
            }
            if (!string.IsNullOrEmpty(ServiceName))
            {
                services = services.FindAll(service => service.ServiceName.Contains(ServiceName));
            }
            return services;
        }

        public async Task<Service> GetOneServiceAsync(int id)
        {
            Service service = await _serviceRepository.GetOneServiceAsync(id);
            return service;
        }

        public async Task<bool> AddServiceAsync(Service service)
        {
            bool bRet = await _serviceRepository.AddServiceAsync(service);
            return bRet;
        }

        public async Task<bool> UpdateServiceAsync(Service service)
        {
            bool bRet = await _serviceRepository.UpdateServiceAsync(service);
            return bRet;
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            bool bRet = await _serviceRepository.DeleteServiceAsync(id);
            return bRet;
        }
    }
}