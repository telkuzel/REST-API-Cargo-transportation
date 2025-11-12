using CargoTransportation.Dtos.Truck;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using CargoTransportation.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CargoTransportation.Controllers
{
    [Route("api/trucks")]
    [ApiController]
    public class TruckController : Controller
    {
        private readonly ITruckRepository _truckRepo;
        public TruckController(ITruckRepository truckRepo)
        {
            _truckRepo = truckRepo;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var trucks = _truckRepo.GetAll();
            List<TruckDto> result = new List<TruckDto>();
            foreach (var truck in trucks)
            {
                result.Add(truck.ToTruckDto());
            }
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var trucks = _truckRepo.GetAll(query);
            List<TruckDto> result = new List<TruckDto>();
            foreach (var truck in trucks)
            {
                result.Add(truck.ToTruckDto());
            }
            return View(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            Truck truck = _truckRepo.GetById(id);
            if(truck == null)
            {
                return NotFound();
            }
            return Ok(truck);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] UpdateTruckRequestDto truckDto)
        {
            Truck truck = _truckRepo.Update(id, truckDto);
            if( truck == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateTruckRequestDto truckDto)
        {
            Truck truck = _truckRepo.Create(truckDto.ToTruckFromCreateUpdateDto());
            if (truck == null)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            Truck truck = _truckRepo.Delete(id);
            if(truck == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
