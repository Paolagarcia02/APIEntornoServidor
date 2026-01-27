namespace WorkshopAPI.DTOs
{
    public class GetServiceDTO
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = "";
        public string Description { get; set; } = "";
        public double BasePrice { get; set; }
        public int EstimatedDurationMin { get; set; }
        public bool RequiresParts { get; set; }
    }

    public class AddServiceDTO
    {
        public required string ServiceName { get; set; }
        public required string Description { get; set; }
        public required double BasePrice { get; set; }
        public required int EstimatedDurationMin { get; set; }
        public required bool RequiresParts { get; set; }
    }

    public class UpdateServiceDTO
    {
        public required int Id { get; set; }
        public string? ServiceName { get; set; }
        public string? Description { get; set; }
        public double? BasePrice { get; set; }
        public int? EstimatedDurationMin { get; set; }
        public bool? RequiresParts { get; set; }
    }
}