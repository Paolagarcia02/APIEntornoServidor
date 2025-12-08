using MySql.Data.MySqlClient;
using System.Data.Common;
using WorkshopAPI.DTOs;
using WorkshopAPI.Exceptions;
using Microsoft.Extensions.Configuration;

namespace WorkshopAPI.Repositories
{
    public class MechanicRepository : IMechanicRepository
    {
        private readonly string _connectionString;

        public MechanicRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<GetMechanicDTO>> GetMechanicsAsync()
        {
            List<GetMechanicDTO> mechanics = new List<GetMechanicDTO>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, FirstName, LastName, Specialty, Salary, HiringDate FROM Mechanic";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var mechanic = new GetMechanicDTO
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialty = reader.GetString(3),
                                Salary = reader.GetDouble(4), // Corregido: GetDouble
                                HiringDate = reader.GetDateTime(5)
                            };
                            mechanics.Add(mechanic); // Corregido: añadir a la lista
                        }
                    }
                }
            }
            return mechanics;
        }

        public async Task<GetMechanicDTO> GetOneMechanicAsync(int id)
        {
            GetMechanicDTO mechanic = null;

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, FirstName, LastName, Specialty, Salary, HiringDate FROM Mechanic WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            mechanic = new GetMechanicDTO
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialty = reader.GetString(3),
                                Salary = reader.GetDouble(4),
                                HiringDate = reader.GetDateTime(5)
                            };
                        }
                    }
                }
            }
            return mechanic;
        }

        public async Task<bool> AddMechanicAsync(AddMechanicDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Corregido: Quitamos Id del INSERT
                string query = "INSERT INTO Mechanic (FirstName, LastName, Specialty, Salary, HiringDate) VALUES (@FirstName, @LastName, @Specialty, @Salary, @HiringDate)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", dto.FirstName);
                    command.Parameters.AddWithValue("@LastName", dto.LastName);
                    command.Parameters.AddWithValue("@Specialty", dto.Specialty);
                    command.Parameters.AddWithValue("@Salary", dto.Salary);
                    command.Parameters.AddWithValue("@HiringDate", dto.HiringDate);
                    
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

        public async Task<bool> UpdateMechanicAsync(UpdateMechanicDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Mechanic SET "; 

                if (!string.IsNullOrEmpty(dto.FirstName)) query += "FirstName = @FirstName , ";
                if (!string.IsNullOrEmpty(dto.LastName)) query += "LastName = @LastName , ";
                if (!string.IsNullOrEmpty(dto.Specialty)) query += "Specialty = @Specialty , ";
                if (dto.Salary != null) query += "Salary = @Salary, ";
                if (dto.HiringDate != null) query += "HiringDate = @HiringDate , ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", dto.Id);
                    
                    if (!string.IsNullOrEmpty(dto.FirstName)) command.Parameters.AddWithValue("@FirstName", dto.FirstName);
                    if (!string.IsNullOrEmpty(dto.LastName)) command.Parameters.AddWithValue("@LastName", dto.LastName);
                    if (!string.IsNullOrEmpty(dto.Specialty)) command.Parameters.AddWithValue("@Specialty", dto.Specialty);
                    if (dto.Salary != null) command.Parameters.AddWithValue("@Salary", dto.Salary);
                    if (dto.HiringDate != null) command.Parameters.AddWithValue("@HiringDate", dto.HiringDate);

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

        public async Task<bool> DeleteMechanicAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                // Corregido: Typo Mecahnic -> Mechanic
                string query = "DELETE FROM Mechanic WHERE Id = @Id";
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