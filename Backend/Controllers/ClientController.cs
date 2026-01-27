using System.ComponentModel.DataAnnotations;
using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Client>>> GetClients(
            [FromHeader(Name = "DNI")] string dni = "",
            [FromHeader(Name = "FirstName")] string firstName = "")
        {
            List<Client> clients = await _clientService.GetClientsAsync(dni, firstName);
            return Ok(clients);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddClient([FromBody] AddClientDTO dto)
        {
            bool bRet = await _clientService.AddClientAsync(dto);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateClient([FromBody] UpdateClientDTO dto)
        {
            bool bRet = await _clientService.UpdateClientAsync(dto);
            return Ok(bRet);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteClient([FromQuery(Name ="IdClient")][Required] int id)
        {
            bool borrado = await _clientService.DeleteClientAsync(id);
            return Ok(borrado);
        }
    }
}