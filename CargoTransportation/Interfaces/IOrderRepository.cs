using CargoTransportation.Dtos.Order;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAll(QueryObject queryObject);
        List<Order> GetAll();
        List<Order> GetAllWhithAccountId(int id);
        Order? GetById(int id);
        Order Create(Order orderModel);
        Order? Update(int id, UpdateCreateOrderRequestDto orderDto);
        Order? Delete(int id);
    }
}
