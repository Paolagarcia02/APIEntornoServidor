using MySql.Data.MySqlClient;
using System.Data.Common;
using WorkshopAPI.DTOs;
using WorkshopAPI.Exceptions;
using Microsoft.Extensions.Configuration;

namespace WorkshopAPI.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<GetServiceDTO>> GetServicesAsync()
        {
            List<GetServiceDTO> services = new List<GetServiceDTO>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts FROM Service";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var service = new GetServiceDTO
                            {
                                Id = reader.GetInt32(0),
                                ServiceName = reader.GetString(1),
                                Description = reader.GetString(2),
                                BasePrice = reader.GetDouble(3),
                                EstimatedDurationMin = reader.GetInt32(4),
                                RequiresParts = reader.GetBoolean(5)
                            };
                            services.Add(service);
                        }
                    }
                }
            }
            return services;
        }

        public async Task<GetServiceDTO> GetOneServiceAsync(int id)
        {
            GetServiceDTO serviceDTO = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts FROM Service WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            serviceDTO = new GetServiceDTO
                            {
                                Id = reader.GetInt32(0),
                                ServiceName = reader.GetString(1),
                                Description = reader.GetString(2),
                                BasePrice = reader.GetDouble(3),
                                EstimatedDurationMin = reader.GetInt32(4),
                                RequiresParts = reader.GetBoolean(5)
                            };
                        }
                    }
                }
            }
            return serviceDTO;
        }

        public async Task<bool> AddServiceAsync(AddServiceDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Service (ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts) VALUES (@ServiceName, @Description, @BasePrice, @EstimatedDurationMin, @RequiresParts)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceName", dto.ServiceName);
                    command.Parameters.AddWithValue("@Description", dto.Description);
                    command.Parameters.AddWithValue("@BasePrice", dto.BasePrice);
                    command.Parameters.AddWithValue("@EstimatedDurationMin", dto.EstimatedDurationMin);
                    command.Parameters.AddWithValue("@RequiresParts", dto.RequiresParts);
                    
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

        public async Task<bool> UpdateServiceAsync(UpdateServiceDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Service SET "; 

                if (!string.IsNullOrEmpty(dto.ServiceName)) query += "ServiceName = @ServiceName , ";
                if (!string.IsNullOrEmpty(dto.Description)) query += "Description = @Description , ";
                if (dto.BasePrice != null) query += "BasePrice = @BasePrice, ";
                if (dto.EstimatedDurationMin != null) query += "EstimatedDurationMin = @EstimatedDurationMin , ";
                if (dto.RequiresParts != null) query += "RequiresParts = @RequiresParts , ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", dto.Id);
                    
                    if (!string.IsNullOrEmpty(dto.ServiceName)) command.Parameters.AddWithValue("@ServiceName", dto.ServiceName);
                    if (!string.IsNullOrEmpty(dto.Description)) command.Parameters.AddWithValue("@Description", dto.Description);
                    if (dto.BasePrice != null) command.Parameters.AddWithValue("@BasePrice", dto.BasePrice);
                    if (dto.EstimatedDurationMin != null) command.Parameters.AddWithValue("@EstimatedDurationMin", dto.EstimatedDurationMin);
                    if (dto.RequiresParts != null) command.Parameters.AddWithValue("@RequiresParts", dto.RequiresParts);
                    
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

        public async Task<bool> DeleteServiceAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Service WHERE Id = @Id";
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