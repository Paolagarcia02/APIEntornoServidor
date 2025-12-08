using WorkshopAPI.Models;

namespace WorkshopAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; } = "";
        public DateTime EntryDate { get; set; }
        public bool IsFinished { get; set; }
        public int? HourSpent { get; set; }
        public decimal Price { get; set; }

        public Vehicle? Vehicle { get; set; }
        public Mechanic? Mechanic { get; set; }
        public Service? Service { get; set; }

        public Appointment() { }
    }
}