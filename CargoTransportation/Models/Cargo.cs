namespace CargoTransportation.Models
{
    public class Cargo
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public float weight { get; set; }
        public DateTime dateDelete { get; set; } = DateTime.MinValue;
    }
}