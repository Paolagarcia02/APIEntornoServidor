namespace WorkShopAPI.Models
{

    public class Vehicle
    {
        public string LicensePlate { get; set; }
        public string VehicleType { get; set; } = "";
        public string BrandModel { get; set; } = "";
        public DateTime ManufacturingDate { get; set; } = "";
        public int Kilometers { get; set; } = "";
        public bool IsElectric { get; set; }
        public Client Client { get; set; }

        public Vehicle() { }
    }
}