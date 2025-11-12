namespace CargoTransportation.Dtos.Cargo
{
    public class UpdateCargoRequestDto
    {
        public string name { get; set; } = string.Empty;
        public float? weight { get; set; }
    }
}
