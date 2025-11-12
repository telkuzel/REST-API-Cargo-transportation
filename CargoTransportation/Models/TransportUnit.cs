namespace CargoTransportation.Models
{
    public class TransportUnit
    {
        public int id { get; set; }
        public int? idDriver { get; set; }
        public int? idTruck { get; set; }
        public int? idOrder { get; set; }
        public DateTime DateDelete { get; set; } = DateTime.MinValue;

        public Truck? Truck { get; set; }
        public Driver? Driver { get; set; }
        public Order? Order { get; set; }
    }
}
