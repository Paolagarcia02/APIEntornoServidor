using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WorkshopAPI.DTOs;
using WorkshopAPI.Repositories;
using WorkshopAPI.Models;  
using WorkshopAPI.Services;

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Vehicle>>> GetVehicles(
            [FromHeader(Name = "LicensePlate")] string licensePlate = "", 
            [FromHeader(Name = "ClientId")] int clientId = 0, 
            [FromHeader(Name = "BrandModel")] string brandModel = "")
        {
            List<Vehicle> vehicles = await _vehicleService.GetVehiclesAsync(licensePlate, clientId, brandModel);
            return Ok(vehicles);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddVehicle([FromBody] AddVehicleDTO addVehicleDTO)
        {
            bool bRet = await _vehicleService.AddVehicleAsync(addVehicleDTO);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateVehicle([FromBody] UpdateVehicleDTO updateVehicleDTO)
        {
            bool bRet = await _vehicleService.UpdateVehicleAsync(updateVehicleDTO);
            return Ok(bRet);
        }
        
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteVehicle([FromHeader(Name = "LicensePlate")][Required] string licensePlate)
        {
            bool bRet = await _vehicleService.DeleteVehicleAsync(licensePlate);
            return Ok(bRet);
        }
    }
}