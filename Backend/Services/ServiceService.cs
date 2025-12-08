using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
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

        public async Task<List<Service>> GetServicesAsync(string serviceName, double basePrice)
        {
            List<GetServiceDTO> dtos = await _serviceRepository.GetServicesAsync();
            
            List<Service> services = new List<Service>();

            foreach (var dto in dtos)
            {
                services.Add(new Service
                {
                    Id = dto.Id,
                    ServiceName = dto.ServiceName,
                    Description = dto.Description,
                    BasePrice = dto.BasePrice,
                    EstimatedDurationMin = dto.EstimatedDurationMin,
                    RequiresParts = dto.RequiresParts
                });
            }

            if (!string.IsNullOrEmpty(serviceName))
            {
                services = services.FindAll(s => s.ServiceName.Contains(serviceName));
            }
            if (basePrice > 0)
            {
                services = services.FindAll(s => s.BasePrice >= basePrice);
            }

            return services;
        }

        public async Task<Service> GetOneServiceAsync(int id)
        {
            GetServiceDTO dto = await _serviceRepository.GetOneServiceAsync(id);
            
            if (dto == null) return null;

            return new Service
            {
                Id = dto.Id,
                ServiceName = dto.ServiceName,
                Description = dto.Description,
                BasePrice = dto.BasePrice,
                EstimatedDurationMin = dto.EstimatedDurationMin,
                RequiresParts = dto.RequiresParts
            };
        }

        public async Task<bool> AddServiceAsync(AddServiceDTO dto)
        {
            // Pasamos el DTO directamente al repositorio
            return await _serviceRepository.AddServiceAsync(dto);
        }

        public async Task<bool> UpdateServiceAsync(UpdateServiceDTO dto)
        {
            // Pasamos el DTO directamente al repositorio
            return await _serviceRepository.UpdateServiceAsync(dto);
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            return await _serviceRepository.DeleteServiceAsync(id);
        }
    }
}