using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Services;

namespace WorkshopAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Appointment>>> GetAppointments(
            [FromHeader(Name = "LicensePlate")] string licensePlate = "",
            [FromHeader(Name = "IsFinished")] bool? isFinished = null)
        {
            List<Appointment> appointments = await _appointmentService.GetAppointmentsAsync(licensePlate, isFinished);
            return Ok(appointments);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> GetOneAppointment(int id)
        {
            Appointment appointment = await _appointmentService.GetOneAppointmentAsync(id);
            if (appointment == null) return NotFound();
            return Ok(appointment);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> AddAppointment([FromBody] AddAppointmentDTO addAppointmentDTO)
        {
            bool bRet = await _appointmentService.AddAppointmentAsync(addAppointmentDTO);
            return Ok(bRet);
        }

        [HttpPut]
        public async Task<ActionResult<bool>> UpdateAppointment([FromBody] UpdateAppointmentDTO updateAppointmentDTO)
        {
            bool bRet = await _appointmentService.UpdateAppointmentAsync(updateAppointmentDTO);
            return Ok(bRet);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteAppointment([FromHeader(Name = "Id")][Required] int id)
        {
            bool bRet = await _appointmentService.DeleteAppointmentAsync(id);
            return Ok(bRet);
        }
    }
}