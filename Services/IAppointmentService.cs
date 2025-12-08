using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IAppointmentService
    {
        public Task<List<Appointment>> GetAppointmentsAsync(string licensePlate, bool? isFinished);
        
        public Task<Appointment> GetOneAppointmentAsync(int id);
        
        public Task<bool> AddAppointmentAsync(AddAppointmentDTO addAppointmentDTO);
        
        public Task<bool> UpdateAppointmentAsync(UpdateAppointmentDTO updateAppointmentDTO);
        
        public Task<bool> DeleteAppointmentAsync(int id);
    }
}