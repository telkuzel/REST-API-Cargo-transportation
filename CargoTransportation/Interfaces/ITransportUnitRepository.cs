using CargoTransportation.Dtos.TranspotUnit;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface ITransportUnitRepository
    {
        List<TransportUnit> GetAll(QueryObject queryObject);
        List<TransportUnit> GetAll();
        TransportUnit? GetById(int id);
        List<TransportUnit> GetByOrderId(int id);
        List<TransportUnit> GetByTruckId(int id);
        List<TransportUnit> GetByDriverId(int id);
        TransportUnit Create(TransportUnit transportUnitModel);
        TransportUnit? Update(int id, UpdateCreateTransportUnitRequestDto transportUnitDto);
        TransportUnit? Delete(int id);
    }
}
