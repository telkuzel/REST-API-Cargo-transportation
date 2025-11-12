using CargoTransportation.Data;
using CargoTransportation.Dtos.TranspotUnit;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Repository
{
    public class TransportUnitRepository : ITransportUnitRepository
    {
        private readonly AppDBContext _context;
        public TransportUnitRepository(AppDBContext appDBContext)
        {
            _context = appDBContext;
        }
        public TransportUnit Create(TransportUnit transportUnitModel)
        {
            Driver driver = _context.drivers.Find(transportUnitModel.idDriver);
            if (driver == null)
                return null;
            Truck truck = _context.trucks.Find(transportUnitModel.idTruck);
            if (truck == null)
                return null;
            Order order = _context.orders.Find(transportUnitModel.idOrder);
            if (order == null)
                return null;
            driver.isOnOrder = true;
            truck.isOnOrder = true;
            _context.transportUnits.Add(transportUnitModel);
            _context.SaveChanges();
            return transportUnitModel;
        }

        public TransportUnit? Delete(int id)
        {
            TransportUnit existingTransportUnit = _context.transportUnits.FirstOrDefault(x => x.id == id);
            if (existingTransportUnit == null || existingTransportUnit.DateDelete != DateTime.MinValue)
            {
                return null;
            }
            //existingTransportUnit.Truck.isOnOrder = false;
            //existingTransportUnit.Driver.isOnOrder = false;
            Truck truck = _context.trucks.FirstOrDefault(x => x.id == existingTransportUnit.idTruck);
            if (truck != null)
            {
                truck.DateDelete = DateTime.Now;
            }
            Driver driver = _context.drivers.FirstOrDefault(driver => driver.id == existingTransportUnit.idDriver);
            if(driver != null)
            {
                driver.DateDelete = DateTime.Now;
            }
            existingTransportUnit.DateDelete = DateTime.Now;
            _context.SaveChanges();
            return existingTransportUnit;
        }

        public List<TransportUnit> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.transportUnits.Where(item => item.DateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public List<TransportUnit> GetAll()
        {
            return _context.transportUnits.Where(item => item.DateDelete == DateTime.MinValue).ToList();
        }

        public List<TransportUnit> GetByDriverId(int id)
        {
            return _context.transportUnits.Where(x => x.idDriver == id && x.DateDelete == DateTime.MinValue).ToList();
        }

        public TransportUnit? GetById(int id)
        {
            return _context.transportUnits.Find(id);
        }

        public List<TransportUnit> GetByOrderId(int id)
        {
            return _context.transportUnits.Where(x => x.idOrder == id && x.DateDelete == DateTime.MinValue).ToList();
        }

        public List<TransportUnit> GetByTruckId(int id)
        {
            return _context.transportUnits.Where(x => x.idTruck == id && x.DateDelete == DateTime.MinValue).ToList();
        }

        public TransportUnit? Update(int id, UpdateCreateTransportUnitRequestDto transportUnitDto)
        {
            TransportUnit existingTransportUnit = _context.transportUnits.FirstOrDefault(x => x.id == id);
            if (existingTransportUnit == null)
            {
                return null;
            }
            existingTransportUnit.idDriver = transportUnitDto.idDriver;
            existingTransportUnit.idTruck = transportUnitDto.idTruck;
            existingTransportUnit.idOrder = transportUnitDto.idOrder;

            _context.SaveChanges();
            return existingTransportUnit;
        }
    }
}
