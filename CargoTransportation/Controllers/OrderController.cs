using CargoTransportation.Data;
using CargoTransportation.Dtos.Order;
using CargoTransportation.Interfaces;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using Microsoft.AspNetCore.Mvc;

namespace CargoTransportation.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : Controller
    { 
        private readonly IOrderRepository _OrderRepo;
        public OrderController(AppDBContext appDBContext, IOrderRepository OrderRepo)
        {
            _OrderRepo = OrderRepo;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var Orders = _OrderRepo.GetAll();
            List<OrderDto> TransportUnitsDto = new List<OrderDto>();
            foreach (Order order in Orders)
            {
                TransportUnitsDto.Add(order.ToOrderDto());
            }
            return Ok(TransportUnitsDto);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var orders = _OrderRepo.GetAll(query);
            List<OrderDto> transportUnitDto = new List<OrderDto>();
            foreach (Order order in orders)
            {
                transportUnitDto.Add(order.ToOrderDto());
            }
            return Ok(transportUnitDto);
        }

        [HttpGet("account/{id}")]
        public IActionResult GetAllWhithAccountID([FromRoute] int id)
        {
            var orders = _OrderRepo.GetAllWhithAccountId(id);
            List<OrderDto> transportUnitDto = new List<OrderDto>();
            foreach (Order order in orders)
            {
                transportUnitDto.Add(order.ToOrderDto());
            }
            return Ok(transportUnitDto);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var order = _OrderRepo.GetById(id);
            if (order == null || order.DateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(order.ToOrderDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus([FromRoute] int id, [FromBody] UpdateCreateOrderRequestDto OrderDto)
        {
            Order order = _OrderRepo.Update(id, OrderDto);
            if (order == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] UpdateCreateOrderRequestDto orderDto)
        {
            var OrderModel = orderDto.ToOrderFromUpdateCreateDto();
            _OrderRepo.Create(OrderModel);
            return CreatedAtAction(nameof(GetById), new { id = OrderModel.id }, OrderModel.ToOrderDto());
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            Order order = _OrderRepo.Delete(id);
            if (order == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
