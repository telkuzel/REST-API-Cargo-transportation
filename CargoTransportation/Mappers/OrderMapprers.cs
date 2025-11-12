using CargoTransportation.Models;
using CargoTransportation.Dtos.Order;

namespace CargoTransportation.Mappers
{
    public static class OrderMapprers
    {
        public static OrderDto ToOrderDto(this Order order)
        {
            return new OrderDto
            {
                arrivalCity = order.arrivalCity,
                departureCity = order.departureCity,
                isComplete = order.isComplete,
                id = order.id,
                idCargo = order.idCargo,
                idCustomerAccount = order.idCustomerAccount,
            };
        }

        public static Order ToOrderFromUpdateCreateDto(this UpdateCreateOrderRequestDto orderDto)
        {
            return new Order
            {
                arrivalCity = orderDto.arrivalCity,
                departureCity = orderDto.departureCity,
                isComplete = orderDto.isComplete,
                idCargo = orderDto.idCargo,
                idCustomerAccount = orderDto.idCustomerAccount,
            };
        }
    }
}
