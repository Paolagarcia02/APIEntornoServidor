namespace WorkShopAPI.Models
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

        public Client(string DNI, string firstName, string lastName, string telephone, string email, bool isCompany)
        {
            DNI = DNI;
            FirstName = firstName;
            LastName = lastName;
            Telephone = telephone;
            Email = email;
            IsCompany = isCompany;
        }

        public Client() { }

        public override void getDetails()
        {
            String company = IsCompany ? "Yes" : "No";
            Console.WriteLine($"Client: {DNI}, Name {FirstName}, Surname {LastName}, Telephone: {Telephone}, Email: {Email}, Is company?: {company}");
        }
    }
}