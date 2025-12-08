using System.ComponentModel.DataAnnotations;
using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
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
        public async Task<ActionResult<List<Mechanic>>> GetMechanics(
            [FromHeader(Name = "FirstName")] string firstName = "",
            [FromHeader(Name = "LastName")] string lastName = "")
        {
            List<Mechanic> mechanics = await _mechanicService.GetMechanicsAsync(firstName, lastName);
            return Ok(mechanics);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddMechanic([FromBody] AddMechanicDTO dto)
        {
            bool bRet = await _mechanicService.AddMechanicAsync(dto);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateMechanic([FromBody] UpdateMechanicDTO dto)
        {
            bool bRet = await _mechanicService.UpdateMechanicAsync(dto);
            return Ok(bRet);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteMechanic([FromQuery(Name ="IdMechanic")][Required] int id)
        {
            bool borrado = await _mechanicService.DeleteMechanicAsync(id);
            return Ok(borrado);
        }
    }
}