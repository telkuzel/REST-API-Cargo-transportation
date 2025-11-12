using CargoTransportation.Data;
using CargoTransportation.Dtos.Truck;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CargoTransportation.Repository
{
    public class TruckRepository : ITruckRepository
    {
        private readonly AppDBContext _context;
        //private readonly ITransportUnitRepository _transportUnitRepository;
        public TruckRepository(AppDBContext appDBContext/*, ITransportUnitRepository transportUnitRepository*/)
        {
            _context = appDBContext;
            //_transportUnitRepository = transportUnitRepository;
        }
        public Truck Create(Truck truckModel)
        {
            _context.trucks.Add(truckModel);
            _context.SaveChanges();
            return truckModel;
        }

        public Truck? Delete(int id)
        {
            Truck truck = _context.trucks.FirstOrDefault(x => x.id == id);
            if(truck == null)
            {
                return null;
            }
            truck.DateDelete = DateTime.Now;
            TransportUnit tu = _context.transportUnits.FirstOrDefault(x => x.idTruck == id);
            
            if (tu != null)
            {
                tu.DateDelete = DateTime.Now;
            }
            _context.SaveChanges();
            return truck;
        }

        public List<Truck> GetAll()
        {
            var trucks = _context.trucks.Where(x => x.DateDelete == DateTime.MinValue).ToList();
            return trucks;
        }

        public List<Truck> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.trucks.Where(item => item.DateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public Truck? GetById(int id)
        {
            return _context.trucks.Find(id);
        }

        public Truck? Update(int id, UpdateTruckRequestDto truckDto)
        {
            Truck existingTruck = _context.trucks.FirstOrDefault(x => x.id == id);
            if (existingTruck == null)
            {
                return null;
            }
            existingTruck.brand = truckDto.brand ?? existingTruck.brand;
            existingTruck.loadCapacity = truckDto.loadCapacity ?? existingTruck.loadCapacity;
            existingTruck.plate = truckDto.plate ?? existingTruck.plate;
            existingTruck.isOnOrder = truckDto.isOnOrder ?? existingTruck.isOnOrder;
            _context.SaveChanges();
            return existingTruck;
        }
    }
}
