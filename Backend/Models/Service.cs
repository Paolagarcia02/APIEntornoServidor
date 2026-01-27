namespace WorkshopAPI.Models
{
    
    public class Service
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = "";
        public string Description { get; set; } = "";
        public double BasePrice { get; set; }
        public int EstimatedDurationMin { get; set; }
        public bool RequiresParts { get; set; }

        public Service(){}

    }
}
