using System.Data.Common;
using WorkshopAPI.Exceptions;
using WorkshopAPI.models;
using MySql.Data.MySqlClient;

namespace WorkshopAPI.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(Iconfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<Service>> GetServicesAsync()
        {
            List<Service> services = new List<Service>();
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
                            var service = new Service
                            {
                                Id = reader.GetInt32(0),
                                ServiceName = reader.GetString(1),
                                Description = reader.GetString(2),
                                BasePrice = (double)reader.GetString(3),
                                EstimatedDurationMin = reader.GetInt(4),
                                RequiresParts = reader.GetBoolean(5)
                            };
                            services.Add(service);
                        }
                    }
                }
            }
            return services;
        }

        public async Task<Service> GetOneServiceAsync(int id)
        {
            Service service = new Service
            {
                Id = id
            };

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts FROM Service WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            service = new Service
                            {
                                Id = reader.GetInt32(0),
                                ServiceName = reader.GetString(1),
                                Description = reader.GetString(2),
                                BasePrice = (double)reader.GetString(3),
                                EstimatedDurationMin = reader.GetInt(4),
                                RequiresParts = reader.GetBoolean(5)
                            };
                        }
                    }
                }
            }

            return service;
        }


        public Task<bool> AddServiceAsync(Service service)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Service (Id, ServiceName, Description, BasePrice, EstimatedDurationMin, RequiresParts) VALUES (@Id, @ServiceName, @Description, @BasePrice, @EstimatedDurationMin, @RequiresParts)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", service.Id);
                    command.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                    command.Parameters.AddWithValue("@Description", service.Description);
                    command.Parameters.AddWithValue("@BasePrice", service.BasePrice);
                    command.Parameters.AddWithValue("@EstimatedDurationMin", service.EstimatedDurationMin);
                    command.Parameters.AddWithValue("@RequiresParts", service.RequiresParts);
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


        public async Task<bool> UpdateServiceAsync(Service service)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Service SET Id = Id, ";
                if (!string.IsNullOrEmpty(service.ServiceName)) query += "ServiceName = @ServiceName , ";
                if (!string.IsNullOrEmpty(service.Description)) query += "Description = @Description , ";
                if (service.BasePrice != null) query += "BasePrice = @BasePrice, ";
                if (service.EstimatedDurationMin > 0) query += "EstimatedDurationMin = @EstimatedDurationMin , ";
                if (service.RequiresParts != null) query += "RequiresParts = @RequiresParts , ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", service.Id);
                    if (!string.IsNullOrEmpty(service.ServiceName)) command.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                    if (!string.IsNullOrEmpty(service.Description)) command.Parameters.AddWithValue("@Description", service.Description);
                    if (service.EstimatedDurationMin > 0) command.Parameters.AddWithValue("@EstimatedDurationMin", service.EstimatedDurationMin);
                    if (service.RequiresParts != null) command.Parameters.AddWithValue("@RequiresParts", service.RequiresParts);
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

