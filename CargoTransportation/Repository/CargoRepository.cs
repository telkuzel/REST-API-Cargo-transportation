using CargoTransportation.Data;
using CargoTransportation.Dtos.Cargo;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CargoTransportation.Repository
{
    public class CargoRepository : ICargoRepository
    {
        private readonly AppDBContext _context;
        public CargoRepository(AppDBContext appDBContext)
        {
            _context = appDBContext;
        }
        public Cargo Create(Cargo CargoModel)
        {
            _context.cargos.Add(CargoModel);
            _context.SaveChanges();
            return CargoModel;
        }

        public Cargo? Delete(int id)
        {
            Cargo cargo = _context.cargos.FirstOrDefault(x => x.id == id);
            if (cargo == null)
            {
                return null;
            }
            cargo.dateDelete = DateTime.Now;
            _context.SaveChanges();
            return cargo;
        }

        public List<Cargo> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.cargos.Where(item => item.dateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public List<Cargo> GetAll()
        {
            return _context.cargos.Where(item => item.dateDelete == DateTime.MinValue).ToList();
        }

        public Cargo? GetById(int id)
        {
            return _context.cargos.Find(id);
        }

        public Cargo? Update(int id, UpdateCargoRequestDto cargoDto)
        {
            Cargo existingCargo = _context.cargos.FirstOrDefault(x =>x.id == id);
            if (existingCargo == null)
            {
                return null;
            }
            existingCargo.weight = cargoDto.weight ?? existingCargo.weight;
            existingCargo.name = cargoDto.name ?? existingCargo.name;
            _context.SaveChanges();
            return existingCargo;
        }
    }
}
