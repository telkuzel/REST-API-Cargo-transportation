using CargoTransportation.Data;
using CargoTransportation.Dtos.Cargo;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using CargoTransportation.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoTransportation.Controllers
{
    [Route("api/cargoes")]
    [ApiController]
    public class CargoController : Controller
    {
        private readonly ICargoRepository _cargoRepo;
        public CargoController(ICargoRepository cargoRepository )
        {
            _cargoRepo = cargoRepository;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var cargos = _cargoRepo.GetAll();
            List<CargoDto> cargosDto = new List<CargoDto>();
            foreach (Cargo cargo in cargos)
            {
                cargosDto.Add(cargo.ToCargoDto());
            }
            return Ok(cargosDto);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var cargos = _cargoRepo.GetAll(query);
            List<CargoDto> cargosDto = new List<CargoDto>();
            foreach (Cargo cargo in cargos)
            {
                cargosDto.Add(cargo.ToCargoDto());
            }
            return Ok(cargosDto);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var cargo = _cargoRepo.GetById(id);
            if (cargo == null || cargo.dateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(cargo.ToCargoDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus([FromRoute] int id, [FromBody] UpdateCargoRequestDto cargoDto)
        {
            Cargo cargo = _cargoRepo.Update(id, cargoDto);
            if(cargo == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] UpdateCargoRequestDto cargoDto)
        {
            var cargoModel = cargoDto.ToCargoFromCreateDto();
            _cargoRepo.Create(cargoModel);
            return CreatedAtAction(nameof(GetById), new { id = cargoModel.id }, cargoModel.ToCargoDto());
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            Cargo cargo = _cargoRepo.Delete(id);
            if(cargo == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
