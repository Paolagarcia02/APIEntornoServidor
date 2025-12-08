using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IVehicleService
    {
        public Task<List<Vehicle>> GetVehiclesAsync(string licensePlate, int clientId, string brandModel);

        public Task<Vehicle> GetOneVehicleAsync(string licensePlate);

        public Task<bool> AddVehicleAsync(AddVehicleDTO addVehicleDTO);

        public Task<bool> UpdateVehicleAsync(UpdateVehicleDTO updateVehicleDTO);

        public Task<bool> DeleteVehicleAsync(string licensePlate);
    }
}