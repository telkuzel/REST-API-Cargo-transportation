using CargoTransportation.Data;
using CargoTransportation.Dtos.Driver;
using CargoTransportation.Interfaces;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using Microsoft.AspNetCore.Mvc;

namespace CargoTransportation.Controllers
{
    [Route("api/drivers")]
    [ApiController]
    public class DriverController : Controller
    {
        private readonly IDriverRepository _driverRepo;
        public DriverController(IDriverRepository driverRepo)
        {
            _driverRepo = driverRepo;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var drivers = _driverRepo.GetAll();
            List<DriverDto> driversDto = new List<DriverDto>();
            foreach (Driver driver in drivers)
            {
                driversDto.Add(driver.ToDriverDto());
            }
            return Ok(driversDto);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var drivers = _driverRepo.GetAll(query);
            List<DriverDto> driversDto = new List<DriverDto>();
            foreach (Driver driver in drivers)
            {
                driversDto.Add(driver.ToDriverDto());
            }
            return Ok(driversDto);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id) 
        {
            var driver = _driverRepo.GetById(id);
            if (driver == null || driver.DateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(driver.ToDriverDto());
        }

        [HttpGet("account/{id}")]
        public IActionResult GetByAccountId([FromRoute] int id)
        {
            var driver = _driverRepo.GetByAccountId(id);
            if (driver == null || driver.DateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(driver.ToDriverDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus([FromRoute] int id,[FromBody] UpdateDriverRequestDto driverDto)
        {
            Driver driver = _driverRepo.Update(id, driverDto);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateDriverRequestDto driverDto)
        {
            var driverModel = driverDto.ToDriverFromCreateDto();
            _driverRepo.Create(driverModel);
            return CreatedAtAction(nameof(GetById), new { id  = driverModel.id}, driverModel.ToDriverDto());
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            Driver driver = _driverRepo.Delete(id);
            if(driver == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
