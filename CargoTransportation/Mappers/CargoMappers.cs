using CargoTransportation.Dtos.Cargo;
using CargoTransportation.Models;

namespace CargoTransportation.Mappers
{
    public static class CargoMappers
    {
        public static CargoDto ToCargoDto(this Cargo cargoModel)
        {
            return new CargoDto
            {
                id = cargoModel.id,
                name = cargoModel.name,
                weight = cargoModel.weight,
            };
        }

        public static Cargo ToCargoFromCargoDto(this CargoDto cargoDto)
        {
            return new Cargo
            {
                id = cargoDto.id,
                name = cargoDto.name,
                weight = cargoDto.weight ?? 0
            };
        }

        public static Cargo ToCargoFromCreateDto(this UpdateCargoRequestDto cargoDto)
        {
            return new Cargo
            {
                name = cargoDto.name,
                weight = cargoDto?.weight ?? 0
            };
        }
    }
}
