using WorkshopAPI.DTOs;

namespace WorkshopAPI.Repositories
{
    public interface IVehicleRepository
    {
        
        public Task<List<GetVehicleDTO>> GetVehiclesAsync();
        public Task<GetVehicleDTO> GetOneVehicleAsync(string licensePlate);

        public Task<bool> AddVehicleAsync(AddVehicleDTO addVehicleDTO);

        public Task<bool> UpdateVehicleAsync(UpdateVehicleDTO updateVehicleDTO);

        public Task<bool> DeleteVehicleAsync(string licensePlate);
    }
}