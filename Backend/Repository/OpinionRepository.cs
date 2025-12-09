using MySql.Data.MySqlClient;
using System.Data.Common;
using WorkshopAPI.DTOs;
using WorkshopAPI.Exceptions;
using Microsoft.Extensions.Configuration;

namespace WorkshopAPI.Repositories
{
    public class OpinionRepository : IOpinionRepository
    {
        private readonly string _connectionString;

        public OpinionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
        }


        public async Task<List<GetOpinionDTO>> GetOpinionsAsync()
        {
            List<GetOpinionDTO> opinions = new List<GetOpinionDTO>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, NameUser, DescriptionText, DateDescription, Rating FROM Opinion";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var opinion = new GetOpinionDTO
                            {
                                Id = reader.GetInt32(0),
                                NameUser = reader.GetString(1),
                                DescriptionText = reader.GetString(2),
                                DateDescription = reader.GetDateTime(3),
                                Rating = reader.GetInt32(4)
                            };
                            opinions.Add(opinion);
                        }
                    }
                }
            }
            return opinions;
        }
        public async Task<GetOpinionDTO> GetOneOpinionAsync(int rating)
        {
            GetOpinionDTO opinion = null;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, NameUser, DescriptionText, DateDescription, Rating FROM Opinion WHERE Rating = @Rating";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Rating", rating);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            opinion = new GetOpinionDTO
                            {
                                Id = reader.GetInt32(0),
                                NameUser = reader.GetString(1),
                                DescriptionText = reader.GetString(2),
                                DateDescription = reader.GetDateTime(3),
                                Rating = reader.GetInt32(4)
                            };
                        }
                    }
                }
            }
            return opinion;
        }

        public async Task<bool> AddOpinionAsync(AddOpinionDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "INSERT INTO Opinion (NameUser, DescriptionText, DateDescription, Rating) VALUES (@NameUser, @DescriptionText, @DateDescription, @Rating)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NameUser", dto.NameUser);
                    command.Parameters.AddWithValue("@DescriptionText", dto.DescriptionText);
                    command.Parameters.AddWithValue("@DateDescription", dto.DateDescription);
                    command.Parameters.AddWithValue("@Rating", dto.Rating);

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

        public async Task<bool> UpdateOpinionAsync(UpdateOpinionDTO dto)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "UPDATE Opinion SET ";

                if (!string.IsNullOrEmpty(dto.NameUser)) query += "NameUser = @NameUser , ";
                if (!string.IsNullOrEmpty(dto.DescriptionText)) query += "DescriptionText = @DescriptionText , ";
                if (dto.DateDescription != null) query += " , DateDescription = @DateDescription ";
                if (dto.Rating != null) query += " , Rating = @Rating ";

                query += " Id = Id WHERE Id = @Id ;";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", dto.Id);

                    if (!string.IsNullOrEmpty(dto.NameUser)) command.Parameters.AddWithValue("@NameUser", dto.NameUser);
                    if (!string.IsNullOrEmpty(dto.DescriptionText)) command.Parameters.AddWithValue("@DescriptionText", dto.DescriptionText);
                    if (dto.DateDescription != null) command.Parameters.AddWithValue("@DateDescription", dto.DateDescription);
                    if (dto.Rating != null) command.Parameters.AddWithValue("@Rating", dto.Rating);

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

        public async Task<bool> DeleteOpinionAsync(int id)
        {
            bool bRet = true;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM Opinion WHERE Id = @Id";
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