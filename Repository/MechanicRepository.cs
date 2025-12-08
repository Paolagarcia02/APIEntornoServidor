using System.Data.Common;
using WorkshopAPI.Exceptions;
using WorkshopAPI.models;
using MySql.Data.MySqlClient;

namespace WorkshopAPI.Repositories
{
    public class MechanicRepository : IMechanicRepository
    {
        private readonly string _connectionString;

        public MechanicRepository(Iconfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }

        public async Task<List<Mechanic>> GetMechanicsAsync()
        {
            List<Mechanic> mechanics = new List<Mechanic>();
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
                            var mechanic = new Mechanic
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialty = reader.GetString(3),
                                Salary = (double)reader.GetString(4),
                                HiringDate = reader.GetDateTime(5)
                            };
                            mechanics.Add(mechanic);
                        }
                    }
                }
            }
            return mechanics;
        }



        public Task<bool> AddMechanicAsync(Mechanic mechanic)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Mechanic (Id, FirstName, LastName, Specialty, Salary, HiringDate) VALUES (@Id, @FirstName, @LastName, @Specialty, @Salary, @HiringDate)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", mechanic.Id);
                    command.Parameters.AddWithValue("@FirstName", mechanic.FirstName);
                    command.Parameters.AddWithValue("@LastName", mechanic.LastName);
                    command.Parameters.AddWithValue("@Specialty", mechanic.Specialty);
                    command.Parameters.AddWithValue("@Salary", mechanic.Salary);
                    command.Parameters.AddWithValue("@HiringDate", mechanic.HiringDate);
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

        public async Task<Mechanic> GetOneMechanicAsync(int id)
        {
            Mechanic mechanic = new Mechanic
            {
                Id = id
            };

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, FirstName, LastName, Specialty, Salary, HiringDate FROM Mechanic WHERE Id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            mechanic = new Mechanic
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialty = reader.GetString(3),
                                Salary = (double)reader.GetString(4),
                                HiringDate = reader.GetDateTime(5)
                            };
                        }
                    }
                }
            }

            return mechanic;
        }

        public async Task<bool> UpdateMechanicAsync(Mechanic mechanic)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Mechanic SET Id = Id, ";
                if (!string.IsNullOrEmpty(mechanic.FirstName)) query += "FirstName = @FirstName , ";
                if (!string.IsNullOrEmpty(mechanic.LastName)) query += "LastName = @LastName , ";
                if (!string.IsNullOrEmpty(mechanic.Specialty)) query += "Specialty = @Specialty , ";
                if (mechanic.Salary != null) query += "Salary = @Salary, ";
                if (DateTime.Now > mechanic.HiringDate) query += "HiringDate = @HiringDate , ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", mechanic.Id);
                    if (!string.IsNullOrEmpty(mechanic.FirstName)) command.Parameters.AddWithValue("@FirstName", mechanic.FirstName);
                    if (!string.IsNullOrEmpty(mechanic.LastName)) command.Parameters.AddWithValue("@LastName", mechanic.LastName);
                    if (!string.IsNullOrEmpty(mechanic.Specialty)) command.Parameters.AddWithValue("@Specialty", mechanic.Specialty);
                    if (mechanic.Salary > 0) command.Parameters.AddWithValue("@Salary", mechanic.Salary);
                    if (DateTime.Now > mechanic.HiringDate) command.Parameters.AddWithValue("@HiringDate", mechanic.HiringDate);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected != 1)
                    {
                        bRet = false;
                        if (rowsAffected > 1) throw new MoreThanOneRowException();
                    }
                }
            }
        }

        public async Task<bool> DeleteMecahnicAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Mecahnic WHERE Id = @Id";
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