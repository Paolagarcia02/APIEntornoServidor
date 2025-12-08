namespace WorkShopAPI.DTOs
{

    public class GetVehicleDTO
    {
        public required string LicensePlate { get; set; } 
        public required string VehicleType { get; set; }
        public required string BrandModel { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public int Kilometers { get; set; }
        public bool IsElectric { get; set; }
        public int ClientId { get; set; } 

        public GetVehicleDTO() { }
    }

    public class AddVehicleDTO
    {
        public required string LicensePlate { get; set; } 
        public required string VehicleType { get; set; }
        public required string BrandModel { get; set; }
        public required DateTime ManufacturingDate { get; set; }
        public required int Kilometers { get; set; }
        public required bool IsElectric { get; set; }
        public required int ClientId { get; set; }

        public AddVehicleDTO() { }
    }

    public class UpdateVehicleDTO
    {
        public required string LicensePlate { get; set; }
        public string? VehicleType { get; set; }
        public string? BrandModel { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public int? Kilometers { get; set; }
        public bool? IsElectric { get; set; }
        public int? ClientId { get; set; }

        public UpdateVehicleDTO() { }
    }
}