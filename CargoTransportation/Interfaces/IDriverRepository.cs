using CargoTransportation.Dtos.Driver;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface IDriverRepository
    {
        List<Driver> GetAll(QueryObject queryObject);
        List<Driver> GetAll();
        Driver? GetById(int id);
        Driver? GetByAccountId(int accountId);
        Driver Create(Driver driverModel);
        Driver? Update(int id, UpdateDriverRequestDto driverDto);
        Driver? Delete(int id);
    }
}
