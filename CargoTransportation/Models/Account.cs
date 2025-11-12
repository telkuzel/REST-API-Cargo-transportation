namespace CargoTransportation.Models
{
    public class Account
    {
        public int id { get; set; }
        public string login { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public DateTime dateDelete { get; set; } = DateTime.MinValue;

        //public Driver? driver { get; set; }
    }
}
