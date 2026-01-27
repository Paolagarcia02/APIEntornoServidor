using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WorkshopAPI.DTOs;
using WorkshopAPI.Services;
using ServiceModel = WorkshopAPI.Models.Service; 

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService;

        public ServiceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ServiceModel>>> GetServices(
            [FromHeader(Name = "ServiceName")] string serviceName = "",
            [FromHeader(Name = "BasePrice")] double basePrice = 0)
        {
            var services = await _serviceService.GetServicesAsync(serviceName, basePrice);
            return Ok(services);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddService([FromBody] AddServiceDTO dto)
        {
            bool bRet = await _serviceService.AddServiceAsync(dto);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateService([FromBody] UpdateServiceDTO dto)
        {
            bool bRet = await _serviceService.UpdateServiceAsync(dto);
            return Ok(bRet);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteService([FromQuery(Name ="IdService")][Required] int id)
        {
            bool borrado = await _serviceService.DeleteServiceAsync(id);
            return Ok(borrado);
        }
    }
}