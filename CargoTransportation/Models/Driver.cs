namespace CargoTransportation.Models
{
    public class Driver
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string surname { get; set; } = string.Empty;
        public string midlename { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string LicenseCategory { get; set; } = string.Empty;
        public int driveExperience { get; set; }
        public bool isCanWork { get; set; }
        public bool isOnOrder { get; set; }
        public int idAccount { get; set; }

        public Account? account { get; set; }
        //public TransportUnit? transportUnit { get; set; }
        public DateTime DateDelete { get; set; } = DateTime.MinValue;
    }
}
