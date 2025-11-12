using CargoTransportation.Dtos.TranspotUnit;
using CargoTransportation.Models;

namespace CargoTransportation.Mappers
{
    public static class TransportUnitMappers
    {
        public static TransportUnitDto ToTransportUnitDto(this TransportUnit transportUnit)
        {
            return new TransportUnitDto
            {
                id = transportUnit.id,
                idDriver = transportUnit.idDriver,
                idOrder = transportUnit.idOrder,
                idTruck = transportUnit.idTruck,
            };
        }

        public static TransportUnit ToTransportUnitFromCreateUpdateDto(this UpdateCreateTransportUnitRequestDto transportUnit)
        {
            return new TransportUnit
            {
                idDriver = transportUnit.idDriver,
                idOrder = transportUnit.idOrder,
                idTruck = transportUnit.idTruck
            };
        }
    }
}
