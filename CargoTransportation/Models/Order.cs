namespace CargoTransportation.Models
{
    public class Order
    {
        public int id { get; set; }
        public string departureCity { get; set; } = string.Empty;
        public string arrivalCity { get; set; } = string.Empty;
        public bool isComplete { get; set; } = false;
        public int idCargo { get; set; }
        public int idCustomerAccount { get; set; }
        public DateTime DateDelete { get; set; } = DateTime.MinValue;   

        public Cargo? cargo { get; set; }
        public List<TransportUnit> transportUnits { get; set; }
    }
}
