using System.ComponentModel.DataAnnotations;
using WorkshopAPI.models;
using WorkshopAPI.Services;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<ActionResult<List<Service>>> GetServices([FromHeader(Name = "IdService")] int idService = 0, [FromHeader(Name = "ServiceName")] string ServiceName = "")
        {
            List<Service> services = await _serviceService.GetServiceAsync(idService, ServiceName);
            return Ok(services);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddService([FromBody]Service service)
        {
            bool bRet = await _serviceService.AddServiceAsync(service);
            return bRet;
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateService([FromBody]Service service)
        {
            bool bRet = await _serviceService.UpdateServiceAsync(service);
            return bRet;
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteService([FromQuery(Name ="IdService")][Required] int id)
        {
            bool borrado = await _serviceService.DeleteServiceAsync(id);
            return Ok(borrado);
        }
    }
}