namespace CargoTransportation.Dtos.TranspotUnit
{
    public class TransportUnitDto
    {
        public int id { get; set; }
        public int? idDriver { get; set; }
        public int? idTruck { get; set; }
        public int? idOrder { get; set; }
    }
}
