namespace CargoTransportation.Dtos.Driver
{
    public class UpdateDriverRequestDto
    {
        public string name { get; set; } = string.Empty;
        public string surname { get; set; } = string.Empty;
        public string midlename { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string LicenseCategory { get; set; } = string.Empty;
        public int? driveExperience { get; set; }
        public bool? isCanWork { get; set; }
        public bool? isOnOrder { get; set; }
    }
}
