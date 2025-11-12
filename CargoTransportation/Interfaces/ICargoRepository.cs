using CargoTransportation.Dtos.Cargo;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface ICargoRepository
    {
        List<Cargo> GetAll(QueryObject queryObject);
        List<Cargo> GetAll();
        Cargo? GetById(int id);
        Cargo Create(Cargo CargoModel);
        Cargo? Update(int id, UpdateCargoRequestDto cargoDto);
        Cargo? Delete(int id);
    }
}
