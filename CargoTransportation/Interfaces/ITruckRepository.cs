using CargoTransportation.Dtos.Truck;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface ITruckRepository
    {
        List<Truck> GetAll();
        List<Truck> GetAll(QueryObject queryObject);
        Truck? GetById(int id);
        Truck Create(Truck truckModel);
        Truck? Update(int id, UpdateTruckRequestDto truckModel);
        Truck? Delete(int id);
    }
}
