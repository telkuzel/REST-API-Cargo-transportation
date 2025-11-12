namespace CargoTransportation.Dtos.Order
{
    public class OrderDto
    {
        public int id { get; set; }
        public string departureCity { get; set; } = string.Empty;
        public string arrivalCity { get; set; } = string.Empty;
        public bool isComplete { get; set; } = false;
        public int idCargo { get; set; }
        public int idCustomerAccount { get; set; }
    }
}
