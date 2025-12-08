using Models;

namespace WorkshopAPI.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly string _connectionString;

    public ClientRepository(Iconfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
    }

    public async Task<List<Client>> GetClientsAsync()
    {
        List<Client> clients = new List<Client>();
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "SELECT Id, DNI, FirstName, LastName, Telephone, Email, IsCompany from Client";
            using (var command = new MySqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var client = new Client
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

    public async Task<Client> GetOneClientAsync(int id)
    {
        Client cliente = new Client
        {
            id = Id
        };
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "SELECT Id, DNI, FirstName, LastName, Telephone, Email, IsCompany FROM Client WHERE Id = @Id";
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", Id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        cliente = new Client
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
            return cliente;
        }
    }



    public async Task<bool> AddClientAsync(Client client)
    {
        bool bRet = true;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "INSERT INTO Client (Id, DNI, FirstName, LastName, Telephone, Email, IsCompany) VALUES (@Id, @DNI, @FirstName, @LastName, @Telephone, @Email, @IsCompany)";
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id",client.Id);
                command.Parameters.AddWithValue("@DNI", client.DNI);
                command.Parameters.AddWithValue("@FirstName", client.FirstName);
                command.Parameters.AddWithValue("@LastName", client.LastName);
                command.Parameters.AddWithValue("@Telephone", client.Telephone);
                command.Parameters.AddWithValue("@Email", client.Email);
                command.Parameters.AddWithValue("@IsCompany", client.IsCompany);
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


    public async Task<bool> UpdateClientAsync(Client client)
    {
        bool bRet = true;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "UPDATE Client SET Id = Id, ";
            if (!string.IsNullOrEmpty(client.DNI)) query += "DNI = @DNI , ";
            if (!string.IsNullOrEmpty(client.FirstName)) query += "FirstName = @FirstName , ";
            if (!string.IsNullOrEmpty(client.LastName)) query += "LastName = @LastName , ";
            if (!string.IsNullOrEmpty(client.Telephone)) query += "Telephone = @Telephone , ";
            if (!string.IsNullOrEmpty(client.Email)) query += "Email = @Email , ";
            if (client.IsCompany != null) query += "IsCompany = @IsCompany , ";

            query += " Id = Id WHERE Id = @Id ;";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", client.Id);
                if (!string.IsNullOrEmpty(client.DNI)) command.Parameters.AddWithValue("@DNI", client.DNI);
                if (!string.IsNullOrEmpty(client.FirstName)) command.Parameters.AddWithValue("@FirstName", client.FirstName);
                if (!string.IsNullOrEmpty(client.LastName)) command.Parameters.AddWithValue("@LastName", client.LastName);
                if (!string.IsNullOrEmpty(client.Telephone)) command.Parameters.AddWithValue("@Telephone", client.Telephone);
                if (!string.IsNullOrEmpty(client.Email)) command.Parameters.AddWithValue("@Email", client.Email);
                if (client.IsCompany != null) command.Parameters.AddWithValue("@IsCompany", client.IsCompany);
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




