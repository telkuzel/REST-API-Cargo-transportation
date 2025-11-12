using CargoTransportation.Data;
using CargoTransportation.Dtos.Cargo;
using CargoTransportation.Dtos.Order;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CargoTransportation.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDBContext _context;
        //private readonly ICargoRepository _cargoRepository;
        //private readonly ITransportUnitRepository _transportUnitRepository;
        public OrderRepository(AppDBContext appDBContext/*, 
            ICargoRepository cargoRepository, 
            ITransportUnitRepository transportUnitRepository*/)
        {
            _context = appDBContext;
            //_cargoRepository = cargoRepository;
            //_transportUnitRepository = transportUnitRepository;
        }
        public Order Create(Order orderModel)
        {
            _context.orders.Add(orderModel);
            _context.SaveChanges();
            return orderModel;
        }

        public Order? Delete(int id)
        {
            Order order = _context.orders.FirstOrDefault(x => x.id == id);
            if (order == null)
            {
                return null;
            }
            order.DateDelete = DateTime.Now;
            Cargo cargo = _context.cargos.FirstOrDefault(x => x.id ==  order.idCargo);
            if(cargo != null)
            {
                cargo.dateDelete = DateTime.Now;
            }
            var transportUnits = _context.transportUnits.Where(x => x.idOrder == order.id);
            foreach (TransportUnit tu in transportUnits)
            {
                tu.DateDelete = DateTime.Now;
            }
            _context.SaveChanges();
            return order;
        }

        public List<Order> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.orders.Where(item => item.DateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public List<Order> GetAll()
        {
            return _context.orders.Where(item => item.DateDelete == DateTime.MinValue).ToList();
        }

        public List<Order> GetAllWhithAccountId(int id)
        {
            return _context.orders.Where(item => item.DateDelete == DateTime.MinValue 
            && item.idCustomerAccount == id).ToList();
        }

        public Order? GetById(int id)
        {
            return _context.orders.Find(id);
        }

        public Order? Update(int id, UpdateCreateOrderRequestDto orderDto)
        {
            Order existingOrder = _context.orders.FirstOrDefault(x => x.id == id);
            if (existingOrder == null)
            {
                return null;
            }
            existingOrder.arrivalCity = orderDto.arrivalCity;
            existingOrder.idCargo = orderDto.idCargo;
            existingOrder.departureCity = orderDto.departureCity;
            existingOrder.idCustomerAccount = orderDto.idCustomerAccount;
            existingOrder.isComplete = orderDto.isComplete;
            _context.SaveChanges();
            return existingOrder;
        }
    }
}
