using System;

namespace WorkshopAPI.DTOs
{
    public class GetOpinionDTO
    {
        public int Id { get; set; }
        public string NameUser { get; set; } = "";
        public string DescriptionText { get; set; } = "";
        public DateTime DateDescription { get; set; }
        public int Rating { get; set; }

        public GetOpinionDTO() { }
    }

    public class AddOpinionDTO
    {
        public int Id { get; set; }
        public string NameUser { get; set; } = "";
        public string DescriptionText { get; set; } = "";
        public DateTime DateDescription { get; set; }
        public int Rating { get; set; }

        public AddOpinionDTO() { }
    }

    public class UpdateOpinionDTO
    {
        public int Id { get; set; }
        public string? NameUser { get; set; } = "";
        public string? DescriptionText { get; set; } = "";
        public DateTime? DateDescription { get; set; }
        public int? Rating { get; set; }

        public UpdateOpinionDTO(){}
    }
}
