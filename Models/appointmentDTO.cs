namespace WorkShopAPI.DTOs
{
    public class GetAppointmentDTO
    {
        public required int Id { get; set; }
        public required string IssueDescription { get; set; }
        public DateTime EntryDate { get; set; }
        public bool IsFinished { get; set; }
        public int? HourSpent { get; set; } 
        public decimal Price { get; set; }
        public required string VehicleId { get; set; } 
        public required int MechanicId { get; set; }
        public required int ServiceId { get; set; }

        public GetAppointmentDTO() { }
    }


    public class AddAppointmentDTO
    {
        public required string IssueDescription { get; set; }
        public required DateTime EntryDate { get; set; } 
        public required bool IsFinished { get; set; }
        public int? HourSpent { get; set; }
        public required decimal Price { get; set; }
        
        public required string VehicleId { get; set; } 
        public required int MechanicId { get; set; }
        public required int ServiceId { get; set; }

        public AddAppointmentDTO() { }
    }

    public class UpdateAppointmentDTO
    {
        public required int Id { get; set; } 

        public string? IssueDescription { get; set; }
        public DateTime? EntryDate { get; set; }
        public bool? IsFinished { get; set; }
        public int? HourSpent { get; set; }
        public decimal? Price { get; set; }

        public string? VehicleId { get; set; }
        public int? MechanicId { get; set; }
        public int? ServiceId { get; set; }

        public UpdateAppointmentDTO() { }
    }
}