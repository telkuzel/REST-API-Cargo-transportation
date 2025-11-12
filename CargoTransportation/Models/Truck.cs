namespace CargoTransportation.Models
{
    public class Truck
    {
        public int id {  get; set; }
        public string brand { get; set; } = string.Empty;
        public float loadCapacity { get; set; }
        public string plate { get; set; } = string.Empty;
        public bool isOnOrder { get; set; }
        public DateTime DateDelete { get; set; } = DateTime.MinValue;
        //public TransportUnit? transportUnit { get; set; }
    }
}
