using System.Data;
using System.Data.Common;
using MySql.Data.MySqlClient;
using WorkShopAPI.DTOs;
using WorkShopAPI.Exceptions;
using Microsoft.Extensions.Configuration; // Necesario para IConfiguration

namespace WorkShopAPI.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly string _connectionString;

        public AppointmentRepository(IConfiguration configuration)
        {
            // Asegúrate que el nombre "AutocareDB" coincida con tu appsettings.json
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<GetAppointmentDTO>> GetAppointmentsAsync()
        {
            List<GetAppointmentDTO> appointments = new List<GetAppointmentDTO>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // OJO: El orden de columnas aquí debe coincidir con el reader.Get... de abajo
                string query = "SELECT Id, IssueDescription, EntryDate, IsFinished, HourSpent, Price, VehicleId, MechanicId, ServiceId FROM Appointment;";
                
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            GetAppointmentDTO appointment = new GetAppointmentDTO
                            {
                                Id = reader.GetInt32(0),
                                IssueDescription = reader.GetString(1),
                                EntryDate = reader.GetDateTime(2),
                                IsFinished = reader.GetBoolean(3),
                                
                                // IMPORTANTE: HourSpent puede ser NULL en la BD. Hay que comprobarlo.
                                HourSpent = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                                
                                Price = reader.GetDecimal(5),
                                VehicleId = reader.GetString(6), // LicensePlate
                                MechanicId = reader.GetInt32(7),
                                ServiceId = reader.GetInt32(8)
                            };
                            appointments.Add(appointment);
                        }
                    }
                }
            }
            return appointments;
        }

        public async Task<GetAppointmentDTO> GetOneAppointmentAsync(int id)
        {
            GetAppointmentDTO appointmentDTO = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, IssueDescription, EntryDate, IsFinished, HourSpent, Price, VehicleId, MechanicId, ServiceId FROM Appointment WHERE Id = @Id";
                
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            appointmentDTO = new GetAppointmentDTO
                            {
                                Id = reader.GetInt32(0),
                                IssueDescription = reader.GetString(1),
                                EntryDate = reader.GetDateTime(2),
                                IsFinished = reader.GetBoolean(3),
                                HourSpent = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                                Price = reader.GetDecimal(5),
                                VehicleId = reader.GetString(6),
                                MechanicId = reader.GetInt32(7),
                                ServiceId = reader.GetInt32(8)
                            };
                        }
                    }
                }
            }
            return appointmentDTO;
        }

        public async Task<bool> AddAppointmentAsync(AddAppointmentDTO addAppointmentDTO)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Appointment (IssueDescription, EntryDate, IsFinished, HourSpent, Price, VehicleId, MechanicId, ServiceId) " +
                               "VALUES (@IssueDescription, @EntryDate, @IsFinished, @HourSpent, @Price, @VehicleId, @MechanicId, @ServiceId);";
                
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IssueDescription", addAppointmentDTO.IssueDescription);
                    command.Parameters.AddWithValue("@EntryDate", addAppointmentDTO.EntryDate);
                    command.Parameters.AddWithValue("@IsFinished", addAppointmentDTO.IsFinished);
                    command.Parameters.AddWithValue("@HourSpent", (object)addAppointmentDTO.HourSpent ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Price", addAppointmentDTO.Price);
                    command.Parameters.AddWithValue("@VehicleId", addAppointmentDTO.VehicleId);
                    command.Parameters.AddWithValue("@MechanicId", addAppointmentDTO.MechanicId);
                    command.Parameters.AddWithValue("@ServiceId", addAppointmentDTO.ServiceId);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected != 1)
                    {
                        bRet = false;
                        if (rowsAffected > 1) throw new MoreThanOneRowException();
                    }
                }
            }
            return bRet;
        }

        public async Task<bool> UpdateAppointmentAsync(UpdateAppointmentDTO updateAppointmentDTO)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                
                string query = "UPDATE Appointment SET Id = Id ";

                if (!string.IsNullOrEmpty(updateAppointmentDTO.IssueDescription)) query += " , IssueDescription = @IssueDescription ";
                if (updateAppointmentDTO.EntryDate != null) query += " , EntryDate = @EntryDate ";
                if (updateAppointmentDTO.IsFinished != null) query += " , IsFinished = @IsFinished ";
                if (updateAppointmentDTO.HourSpent != null) query += " , HourSpent = @HourSpent ";
                if (updateAppointmentDTO.Price != null) query += " , Price = @Price ";
                if (!string.IsNullOrEmpty(updateAppointmentDTO.VehicleId)) query += " , VehicleId = @VehicleId ";
                if (updateAppointmentDTO.MechanicId != null) query += " , MechanicId = @MechanicId ";
                if (updateAppointmentDTO.ServiceId != null) query += " , ServiceId = @ServiceId ";

                query += " WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(updateAppointmentDTO.IssueDescription)) command.Parameters.AddWithValue("@IssueDescription", updateAppointmentDTO.IssueDescription);
                    if (updateAppointmentDTO.EntryDate != null) command.Parameters.AddWithValue("@EntryDate", updateAppointmentDTO.EntryDate);
                    if (updateAppointmentDTO.IsFinished != null) command.Parameters.AddWithValue("@IsFinished", updateAppointmentDTO.IsFinished);
                    if (updateAppointmentDTO.HourSpent != null) command.Parameters.AddWithValue("@HourSpent", updateAppointmentDTO.HourSpent);
                    if (updateAppointmentDTO.Price != null) command.Parameters.AddWithValue("@Price", updateAppointmentDTO.Price);
                    if (!string.IsNullOrEmpty(updateAppointmentDTO.VehicleId)) command.Parameters.AddWithValue("@VehicleId", updateAppointmentDTO.VehicleId);
                    if (updateAppointmentDTO.MechanicId != null) command.Parameters.AddWithValue("@MechanicId", updateAppointmentDTO.MechanicId);
                    if (updateAppointmentDTO.ServiceId != null) command.Parameters.AddWithValue("@ServiceId", updateAppointmentDTO.ServiceId);

                    command.Parameters.AddWithValue("@Id", updateAppointmentDTO.Id);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected != 1)
                    {
                        bRet = false;
                        if (rowsAffected > 1) throw new MoreThanOneRowException();
                    }
                }
            }
            return bRet;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = " DELETE FROM Appointment WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected != 1)
                    {
                        bRet = false;
                        if (rowsAffected > 1) throw new MoreThanOneRowException();
                    }
                }
            }
            return bRet;
        }
    }
}