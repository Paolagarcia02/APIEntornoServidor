using System.ComponentModel.DataAnnotations;
using WorkshopAPI.models;
using WorkshopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class MechanicController : ControllerBase
    {
        private readonly IMechanicService _mechanicService;

        public MechanicController(IMechanicService mechanicService)
        {
            _mechanicService = mechanicService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Mechanic>>> GetMechanics([FromHeader(Name = "IdMechanic")] int idMechanic = 0, [FromHeader(Name = "FirstName")] string FirstName = "")
        {
            List<Mechanic> mechanics = await _mechanicService.GetMechanicAsync(idMechanic, FirstName);
            return Ok(mechanics);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddMechanic([FromBody]Mechanic mechanic)
        {
            bool bRet = await _mechanicService.AddMechanicAsync(mechanic);
            return bRet;
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateMechanic([FromBody]Mechanic mechanic)
        {
            bool bRet = await _mechanicService.UpdateMechanicAsync(mechanic);
            return bRet;
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteMechanic([FromQuery(Name ="IdMechanic")][Required] int id)
        {
            bool borrado = await _mechanicService.DeleteMechanicAsync(id);
            return Ok(borrado);
        }
    }
}