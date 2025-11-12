using CargoTransportation.Data;
using CargoTransportation.Dtos.Driver;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using Microsoft.EntityFrameworkCore;

namespace CargoTransportation.Repository
{
    public class DriverRepository : IDriverRepository
    {
        private readonly AppDBContext _context;
        //private readonly ITransportUnitRepository _transportUnitRepository;
        public DriverRepository(AppDBContext context/*, ITransportUnitRepository transportUnitRepository*/)
        {
            _context = context;
            //_transportUnitRepository = transportUnitRepository;
        }

        public Driver Create(Driver driverModel)
        {
            driverModel.account = _context.accounts.Find(driverModel.id);
            _context.drivers.Add(driverModel);
            _context.SaveChanges();
            return driverModel;
        }

        public Driver? Delete(int id)
        {
            var driver = _context.drivers.FirstOrDefault(x => x.id == id);
            if (driver == null || driver.DateDelete != DateTime.MinValue)
            {
                return null;
            }
            driver.DateDelete = DateTime.Now;
            //driver.account.dateDelete = DateTime.Now;
            Account account = _context.accounts.FirstOrDefault(x => x.id == driver.idAccount);
            if(account != null)
            {
                account.dateDelete = DateTime.Now;
            }
            TransportUnit tu = _context.transportUnits.FirstOrDefault(x => x.idDriver == id);
            if (tu != null)
            {
                tu.DateDelete = DateTime.Now;
            }
            _context.SaveChanges();
            return driver;
        }
        public List<Driver> GetAll()
        {

            return _context.drivers.Where(item => item.DateDelete == DateTime.MinValue).ToList();
        }

        public List<Driver> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.drivers.Where(item => item.DateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public Driver? GetByAccountId(int accountId)
        {
            return _context.drivers.FirstOrDefault(x => x.idAccount == accountId);
        }

        public Driver? GetById(int id)
        {
            return _context.drivers.Find(id);
        }

        public Driver? Update(int id, UpdateDriverRequestDto driverDto)
        {
            Driver existingDriver = _context.drivers.FirstOrDefault(x => x.id == id);
            if(existingDriver == null)
            {
                return null;
            }
            existingDriver.name = driverDto.name ?? existingDriver.name;
            existingDriver.surname = driverDto.surname ?? existingDriver.surname;
            existingDriver.midlename = driverDto.midlename ?? existingDriver.midlename;
            existingDriver.phoneNumber = driverDto.phoneNumber ?? existingDriver.phoneNumber;
            existingDriver.LicenseCategory = driverDto.LicenseCategory ?? existingDriver.LicenseCategory;
            existingDriver.driveExperience = driverDto.driveExperience ?? existingDriver.driveExperience;
            existingDriver.isCanWork = driverDto.isCanWork ?? existingDriver.isCanWork;
            existingDriver.isOnOrder = driverDto.isOnOrder ?? existingDriver.isOnOrder;
            
            _context.SaveChanges();
            return existingDriver;
        }
    }
}
