using CargoTransportation.Dtos.Truck;
using CargoTransportation.Models;

namespace CargoTransportation.Mappers
{
    public static class TruckMappers
    {
        public static TruckDto ToTruckDto(this Truck truck)
        {
            return new TruckDto
            {
                id = truck.id,
                brand = truck.brand,
                loadCapacity = truck.loadCapacity,
                plate = truck.plate,
                isOnOrder = truck.isOnOrder
            };
        }

        public static Truck ToTruckFromCreateUpdateDto(this CreateTruckRequestDto truckDto)
        {
            return new Truck
            {
                brand = truckDto.brand,
                loadCapacity = truckDto.loadCapacity,
                plate = truckDto.plate,
                isOnOrder = truckDto.isOnOrder
            };
        }
    }
}
