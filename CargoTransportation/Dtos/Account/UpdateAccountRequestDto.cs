namespace CargoTransportation.Dtos.Account
{
    public class UpdateAccountRequestDto
    {
        public string login { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
    }
}
