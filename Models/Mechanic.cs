namespace WorkShopAPI.Models
{

    public class Mechanic
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Specialty { get; set; } = "";
        public double Salary { get; set; }
        public DateTime HiringDate { get; set; }

        public Mechanic() { }
    }
}
