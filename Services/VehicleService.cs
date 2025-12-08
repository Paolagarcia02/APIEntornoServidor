using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IClientService _clientService;

        public VehicleService(IVehicleRepository vehicleRepository, IClientService clientService)
        {
            _vehicleRepository = vehicleRepository;
            _clientService = clientService;
        }
        public async Task<List<Vehicle>> GetVehiclesAsync(string licensePlate, int clientId, string brandModel)
        {
            List<GetVehicleDTO> vehicleDTOs = await _vehicleRepository.GetVehiclesAsync();
            List<Vehicle> vehicles = new List<Vehicle>();

            foreach (GetVehicleDTO dto in vehicleDTOs)
            {
                Vehicle vehicle = new Vehicle
                {
                    LicensePlate = dto.LicensePlate,
                    VehicleType = dto.VehicleType,
                    BrandModel = dto.BrandModel,
                    ManufacturingDate = dto.ManufacturingDate,
                    Kilometers = dto.Kilometers,
                    IsElectric = dto.IsElectric,
                    Client = await _clientService.GetOneClientAsync(dto.ClientId)
                };
                vehicles.Add(vehicle);
            }

            if (!string.IsNullOrEmpty(licensePlate))
            {
                vehicles = vehicles.FindAll(v => v.LicensePlate == licensePlate);
            }

            if (clientId > 0)
            {
                vehicles = vehicles.FindAll(v => v.Client.Id == clientId);
            }

            if (!string.IsNullOrEmpty(brandModel))
            {
                vehicles = vehicles.FindAll(v => v.BrandModel.Contains(brandModel));
            }

            return vehicles;
        }

        public async Task<Vehicle> GetOneVehicleAsync(string licensePlate)
        {
            GetVehicleDTO dto = await _vehicleRepository.GetOneVehicleAsync(licensePlate);
            
            if (dto == null) return null; 
            Vehicle vehicle = new Vehicle
            {
                LicensePlate = dto.LicensePlate,
                VehicleType = dto.VehicleType,
                BrandModel = dto.BrandModel,
                ManufacturingDate = dto.ManufacturingDate,
                Kilometers = dto.Kilometers,
                IsElectric = dto.IsElectric,
                Client = await _clientService.GetOneClientAsync(dto.ClientId)
            };

            return vehicle;
        }
        public async Task<bool> AddVehicleAsync(AddVehicleDTO addVehicleDTO)
        {
            bool bRet = await _vehicleRepository.AddVehicleAsync(addVehicleDTO);
            return bRet;
        }

        public async Task<bool> UpdateVehicleAsync(UpdateVehicleDTO vehicleDTO)
        {
            bool bRet = await _vehicleRepository.UpdateVehicleAsync(vehicleDTO);
            return bRet;
        }

        public async Task<bool> DeleteVehicleAsync(string licensePlate)
        {
            bool bRet = await _vehicleRepository.DeleteVehicleAsync(licensePlate);
            return bRet;
        }
    }
}