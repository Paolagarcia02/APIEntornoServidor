using System.ComponentModel.DataAnnotations;
using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpinionController : ControllerBase
    {
        private readonly IOpinionService _opinionService;

        public OpinionController(IOpinionService opinionService)
        {
            _opinionService = opinionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Opinion>>> GetOpinions(
            [FromHeader(Name = "DateDescription")] DateTime dateDescription = default,
            [FromHeader(Name = "Rating")] int rating = 0)
        {
            List<Opinion> opinions = await _opinionService.GetOpinionsAsync(dateDescription, rating);
            return Ok(opinions);
        }

        [HttpGet("{rating}")]
        public async Task<ActionResult<Opinion>> GetOneOpinion(int rating)
        {
            Opinion opinion = await _opinionService.GetOneOpinionAsync(rating);
            if (opinion == null) return NotFound();
            return Ok(opinion);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddOpinion([FromBody] AddOpinionDTO dto)
        {
            bool bRet = await _opinionService.AddOpinionAsync(dto);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateOpinion([FromBody] UpdateOpinionDTO dto)
        {
            bool bRet = await _opinionService.UpdateOpinionAsync(dto);
            return Ok(bRet);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteOpinion([FromQuery(Name = "IdOpinion")][Required] int id)
        {
            bool borrado = await _opinionService.DeleteOpinionAsync(id);
            return Ok(borrado);
        }
    }
}