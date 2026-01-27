using System;

namespace WorkshopAPI.DTOs
{
    public class GetMechanicDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Specialty { get; set; } = "";
        public double Salary { get; set; }
        public DateTime HiringDate { get; set; }
    }

    public class AddMechanicDTO
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Specialty { get; set; }
        public required double Salary { get; set; }
        public required DateTime HiringDate { get; set; }
    }

    public class UpdateMechanicDTO
    {
        public required int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Specialty { get; set; }
        public double? Salary { get; set; }
        public DateTime? HiringDate { get; set; }
    }
}