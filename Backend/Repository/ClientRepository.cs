using MySql.Data.MySqlClient;
using System.Data.Common;
using WorkshopAPI.DTOs;
using WorkshopAPI.Exceptions;
using Microsoft.Extensions.Configuration;

namespace WorkshopAPI.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly string _connectionString;

        public ClientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<GetClientDTO>> GetClientsAsync()
        {
            List<GetClientDTO> clients = new List<GetClientDTO>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, DNI, FirstName, LastName, Telephone, Email, IsCompany FROM Client";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var client = new GetClientDTO
                            {
                                Id = reader.GetInt32(0),
                                DNI = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Telephone = reader.GetString(4),
                                Email = reader.GetString(5),
                                IsCompany = reader.GetBoolean(6)
                            };
                            clients.Add(client);
                        }
                    }
                }
            }
            return clients;
        }

        public async Task<GetClientDTO> GetOneClientAsync(int id)
        {
            GetClientDTO client = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, DNI, FirstName, LastName, Telephone, Email, IsCompany FROM Client WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            client = new GetClientDTO
                            {
                                Id = reader.GetInt32(0),
                                DNI = reader.GetString(1),
                                FirstName = reader.GetString(2),
                                LastName = reader.GetString(3),
                                Telephone = reader.GetString(4),
                                Email = reader.GetString(5),
                                IsCompany = reader.GetBoolean(6)
                            };
                        }
                    }
                }
            }
            return client;
        }

        public async Task<bool> AddClientAsync(AddClientDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Client (DNI, FirstName, LastName, Telephone, Email, IsCompany) VALUES (@DNI, @FirstName, @LastName, @Telephone, @Email, @IsCompany)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DNI", dto.DNI);
                    command.Parameters.AddWithValue("@FirstName", dto.FirstName);
                    command.Parameters.AddWithValue("@LastName", dto.LastName);
                    command.Parameters.AddWithValue("@Telephone", dto.Telephone);
                    command.Parameters.AddWithValue("@Email", dto.Email);
                    command.Parameters.AddWithValue("@IsCompany", dto.IsCompany);
                    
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

        public async Task<bool> UpdateClientAsync(UpdateClientDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Client SET "; 

                if (!string.IsNullOrEmpty(dto.DNI)) query += "DNI = @DNI , ";
                if (!string.IsNullOrEmpty(dto.FirstName)) query += "FirstName = @FirstName , ";
                if (!string.IsNullOrEmpty(dto.LastName)) query += "LastName = @LastName , ";
                if (!string.IsNullOrEmpty(dto.Telephone)) query += "Telephone = @Telephone , ";
                if (!string.IsNullOrEmpty(dto.Email)) query += "Email = @Email , ";
                if (dto.IsCompany != null) query += "IsCompany = @IsCompany , ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", dto.Id);
                    
                    if (!string.IsNullOrEmpty(dto.DNI)) command.Parameters.AddWithValue("@DNI", dto.DNI);
                    if (!string.IsNullOrEmpty(dto.FirstName)) command.Parameters.AddWithValue("@FirstName", dto.FirstName);
                    if (!string.IsNullOrEmpty(dto.LastName)) command.Parameters.AddWithValue("@LastName", dto.LastName);
                    if (!string.IsNullOrEmpty(dto.Telephone)) command.Parameters.AddWithValue("@Telephone", dto.Telephone);
                    if (!string.IsNullOrEmpty(dto.Email)) command.Parameters.AddWithValue("@Email", dto.Email);
                    if (dto.IsCompany != null) command.Parameters.AddWithValue("@IsCompany", dto.IsCompany);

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

        public async Task<bool> DeleteClientAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Client WHERE Id = @Id";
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