using WorkshopAPI.Models;

namespace WorkshopAPI.Models
{
    public class Opinion
    {
        public int Id { get; set; }
        public string NameUser { get; set; } = "";
        public string DescriptionText { get; set; } = "";
        public DateTime DateDescription { get; set; }
        public int Rating { get; set; }

        public Opinion()
        {

        }
    }
}