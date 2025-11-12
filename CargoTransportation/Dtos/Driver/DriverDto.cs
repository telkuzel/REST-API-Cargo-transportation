namespace CargoTransportation.Dtos.Driver
{
    public class DriverDto
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string surname { get; set; } = string.Empty;
        public string midlename { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string LicenseCategory { get; set; } = string.Empty;
        public int driveExperience { get; set; }
        public int idAccount { get; set; }
        public bool isCanWork { get; set; }
        public bool isOnOrder { get; set; }
    }
}
