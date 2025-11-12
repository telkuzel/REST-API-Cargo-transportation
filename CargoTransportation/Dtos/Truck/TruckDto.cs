namespace CargoTransportation.Dtos.Truck
{
    public class TruckDto
    {
        public int id { get; set; }
        public string brand { get; set; } = string.Empty;
        public float loadCapacity { get; set; }
        public string plate { get; set; } = string.Empty;
        public bool isOnOrder { get; set; }
    }
}
