namespace WorkshopAPI.Models
{

    public class Client
    {
        public int Id { get; set; }
        public string DNI { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsCompany { get; set; }

        public Client() { }
    }
}