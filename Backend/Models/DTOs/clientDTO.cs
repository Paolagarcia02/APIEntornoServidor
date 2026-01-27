namespace WorkshopAPI.DTOs
{
    public class GetClientDTO
    {
        public int Id { get; set; }
        public string DNI { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsCompany { get; set; }
    }

    public class AddClientDTO
    {
        public required string DNI { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Telephone { get; set; }
        public required string Email { get; set; }
        public required bool IsCompany { get; set; }
    }

    public class UpdateClientDTO
    {
        public required int Id { get; set; }
        public string? DNI { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public bool? IsCompany { get; set; }
    }
}