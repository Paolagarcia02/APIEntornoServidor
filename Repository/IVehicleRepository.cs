using WorkShopAPI.DTOs;

namespace WorkShopAPI.Repositories
{
    public interface IVehicleRepository
    {
        
        public Task<List<GetVehicleDTO>> GetVehiclesAsync();

        public Task<bool> AddVehicleAsync(AddVehicleDTO addVehicleDTO);

        public Task<bool> UpdateVehicleAsync(UpdateVehicleDTO updateVehicleDTO);

        public Task<bool> DeleteVehicleAsync(string licensePlate);
    }
}