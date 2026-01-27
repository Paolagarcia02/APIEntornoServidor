using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        
        private readonly IVehicleService _vehicleService;
        private readonly IMechanicService _mechanicService;
        private readonly IServiceService _serviceService;

        public AppointmentService(
            IAppointmentRepository appointmentRepository, 
            IVehicleService vehicleService, 
            IMechanicService mechanicService, 
            IServiceService serviceService)
        {
            _appointmentRepository = appointmentRepository;
            _vehicleService = vehicleService;
            _mechanicService = mechanicService;
            _serviceService = serviceService;
        }

        public async Task<List<Appointment>> GetAppointmentsAsync(string licensePlate, bool? isFinished)
        {

            List<GetAppointmentDTO> appointmentDTOs = await _appointmentRepository.GetAppointmentsAsync();
            List<Appointment> appointments = new List<Appointment>();

            foreach (GetAppointmentDTO dto in appointmentDTOs)
            {
                Appointment appointment = new Appointment
                {
                    Id = dto.Id,
                    IssueDescription = dto.IssueDescription,
                    EntryDate = dto.EntryDate,
                    IsFinished = dto.IsFinished,
                    HourSpent = dto.HourSpent,
                    Price = dto.Price,
                    
                    Vehicle = await _vehicleService.GetOneVehicleAsync(dto.VehicleId),
                    Mechanic = await _mechanicService.GetOneMechanicAsync(dto.MechanicId),
                    Service = await _serviceService.GetOneServiceAsync(dto.ServiceId)
                };
                appointments.Add(appointment);
            }

            if (!string.IsNullOrEmpty(licensePlate))
            {
                appointments = appointments.FindAll(a => a.Vehicle.LicensePlate == licensePlate);
            }

            if (isFinished != null)
            {
                appointments = appointments.FindAll(a => a.IsFinished == isFinished);
            }

            return appointments;
        }

        public async Task<Appointment> GetOneAppointmentAsync(int id)
        {
            GetAppointmentDTO dto = await _appointmentRepository.GetOneAppointmentAsync(id);

            if (dto == null) return null;

            Appointment appointment = new Appointment
            {
                Id = dto.Id,
                IssueDescription = dto.IssueDescription,
                EntryDate = dto.EntryDate,
                IsFinished = dto.IsFinished,
                HourSpent = dto.HourSpent,
                Price = dto.Price,
                
                Vehicle = await _vehicleService.GetOneVehicleAsync(dto.VehicleId),
                Mechanic = await _mechanicService.GetOneMechanicAsync(dto.MechanicId),
                Service = await _serviceService.GetOneServiceAsync(dto.ServiceId)
            };

            return appointment;
        }

        public async Task<bool> AddAppointmentAsync(AddAppointmentDTO addAppointmentDTO)
        {
            bool bRet = await _appointmentRepository.AddAppointmentAsync(addAppointmentDTO);
            return bRet;
        }

        public async Task<bool> UpdateAppointmentAsync(UpdateAppointmentDTO updateAppointmentDTO)
        {
            bool bRet = await _appointmentRepository.UpdateAppointmentAsync(updateAppointmentDTO);
            return bRet;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            bool bRet = await _appointmentRepository.DeleteAppointmentAsync(id);
            return bRet;
        }
    }
}