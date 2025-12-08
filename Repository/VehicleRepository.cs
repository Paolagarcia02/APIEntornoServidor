using System.Data;
using System.Data.Common;
using MySql.Data.MySqlVehicle;
using WorkShopAPI.DTOs;
using WorkShopAPI.Exceptions;

namespace WorkshopAPI.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly string _connectionString;

    public VehicleRepository(Iconfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("AutocareDB") ?? "";
    }

    public async Task<List<GetVehicleDTO>> GetVehiclesAsync()
    {
        List<GetVehicleDTO> vehicles = new List<GetVehicleDTO>();
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "SELECT LicensePlate, VehicleType, BrandModel, ManufacturingDate, Kilometers, IsElectric, ClientId FROM Vehicle;";
            using (var command = new MySqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        GetVehicleDTO vehicle = new GetVehicleDTO
                        {
                            LicensePlate = reader.GetString(0),
                            VehicleType = reader.GetString(1),
                            BrandModel = reader.GetString(2),
                            ManufacturingDate = reader.GetDateTime(3),
                            Kilometers = reader.GetInt32(4),
                            IsElectric = reader.GetBoolean(5),
                            ClientId = reader.GetInt32(6)
                        };
                        vehicles.Add(vehicle);
                    }
                }
            }
        }
        return vehicles;

    }

    public async Task<GetVehicleDTO> GetOneVehicleAsync(string licensePlate)
    {
        GetVehicleDTO vehicleDTO = null;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "SELECT LicensePlate, VehicleType, BrandModel, ManufacturingDate, Kilometers, IsElectric, ClientId FROM Vehicle WHERE LicensePlate = @LicensePlate";
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LicensePlate", licensePlate);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (reader.Read())
                    {
                        vehicleDTO = new GetVehicleDTO
                        {
                            LicensePlate = reader.GetString(0),
                            VehicleType = reader.GetString(1),
                            BrandModel = reader.GetString(2),
                            ManufacturingDate = reader.GetDateTime(3),
                            Kilometers = reader.GetInt32(4),
                            IsElectric = reader.GetBoolean(5),
                            ClientId = reader.GetInt32(6)
                        };
                    }
                }
            }
        }
        return vehicleDTO;
    }




    public async Task<bool> AddVehicleAsync(AddVehicleDTO addVehicleDTO)
    {
        bool bRet = true;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "INSERT INTO Vehicle (LicensePlate, VehicleType, BrandModel, ManufacturingDate, Kilometers, IsElectric, ClientId) " +
                               "VALUES (@LicensePlate, @VehicleType, @BrandModel, @ManufacturingDate, @Kilometers, @IsElectric, @ClientId);";
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LicensePlate", addVehicleDTO.LicensePlate);
                command.Parameters.AddWithValue("@VehicleType", addVehicleDTO.VehicleType);
                command.Parameters.AddWithValue("@BrandModel", addVehicleDTO.BrandModel);
                command.Parameters.AddWithValue("@ManufacturingDate", addVehicleDTO.ManufacturingDate);
                command.Parameters.AddWithValue("@Kilometers", addVehicleDTO.Kilometers);
                command.Parameters.AddWithValue("@IsElectric", addVehicleDTO.IsElectric);
                command.Parameters.AddWithValue("@ClientId", addVehicleDTO.ClientId);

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


    public async Task<bool> UpdateVehicleAsync(UpdateVehicleDTO updateVehicleDTO)
    {
        bool bRet = true;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = "UPDATE Vehicle SET LicensePlate = LicensePlate ";

            if (!string.IsNullOrEmpty(updateVehicleDTO.VehicleType)) query += " , VehicleType = @VehicleType ";
            if (!string.IsNullOrEmpty(updateVehicleDTO.BrandModel)) query += " , BrandModel = @BrandModel ";
            if (updateVehicleDTO.ManufacturingDate != null) query += " , ManufacturingDate = @ManufacturingDate ";
            if (updateVehicleDTO.Kilometers != null) query += " , Kilometers = @Kilometers ";
            if (updateVehicleDTO.IsElectric != null) query += " , IsElectric = @IsElectric ";
            if (updateVehicleDTO.ClientId != null) query += " , ClientId = @ClientId "; // Por si cambiamos de dueño

            query += " WHERE LicensePlate = @LicensePlate ;";

            using (MySqlCommand command = new MySqlCommand(query, conn))
            {
                // Añadimos parámetros solo si no son nulos
                if (!string.IsNullOrEmpty(updateVehicleDTO.VehicleType)) command.Parameters.AddWithValue("@VehicleType", updateVehicleDTO.VehicleType);
                if (!string.IsNullOrEmpty(updateVehicleDTO.BrandModel)) command.Parameters.AddWithValue("@BrandModel", updateVehicleDTO.BrandModel);
                if (updateVehicleDTO.ManufacturingDate != null) command.Parameters.AddWithValue("@ManufacturingDate", updateVehicleDTO.ManufacturingDate);
                if (updateVehicleDTO.Kilometers != null) command.Parameters.AddWithValue("@Kilometers", updateVehicleDTO.Kilometers);
                if (updateVehicleDTO.IsElectric != null) command.Parameters.AddWithValue("@IsElectric", updateVehicleDTO.IsElectric);
                if (updateVehicleDTO.ClientId != null) command.Parameters.AddWithValue("@ClientId", updateVehicleDTO.ClientId);
                command.Parameters.AddWithValue("@LicensePlate", updateVehicleDTO.LicensePlate);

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

    public async Task<bool> DeleteVehicleAsync(string licensePlate)
    {
        bool bRet = true;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = " DELETE FROM Vehicle WHERE LicensePlate = @LicensePlate ;";
        }
        using (var command = new MySqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@LicensePlate", licensePlate);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected != 1)
            {
                bRet = false;
                if (rowsAffected > 1) throw new MoreThanOneRowException();
            }
        }
        return bRet;
    }
}

