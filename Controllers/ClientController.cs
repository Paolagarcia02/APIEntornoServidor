using System.ComponentModel.DataAnnotations;
using WorkshopAPI.models;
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
        public async Task<ActionResult<List<Client>>> GetClients([FromHeader(Name = "IdClient")] int idCLient = 0, [FromHeader(Name = "DNI")] string DNI = "")
        {
            List<Client> clients = await _clientService.GetClientAsync(idClient, DNI);
            return Ok(clients);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddClient([FromBody]Client client)
        {
            bool bRet = await _clientService.AddClientAsync(client);
            return bRet;
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateClient([FromBody]Client client)
        {
            bool bRet = await _clientService.UpdateClientAsync(client);
            return bRet;
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteClient([FromQuery(Name ="IdClient")][Required] int id)
        {
            bool borrado = await _clientService.DeleteClientAsync(id);
            return Ok(borrado);
        }

    }
}