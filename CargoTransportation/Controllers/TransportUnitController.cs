using CargoTransportation.Data;
using CargoTransportation.Dtos.TranspotUnit;
using CargoTransportation.Interfaces;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using Microsoft.AspNetCore.Mvc;

namespace CargoTransportation.Controllers
{
    [Route("api/transportUnits")]
    [ApiController]
    public class TransportUnitController : Controller
    {
        private readonly ITransportUnitRepository _transportUnitRepo;
        public TransportUnitController(AppDBContext appDBContext, ITransportUnitRepository transportUnitRepo)
        {
            _transportUnitRepo = transportUnitRepo;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var transportUnits = _transportUnitRepo.GetAll();
            List<TransportUnitDto> TransportUnitsDto = new List<TransportUnitDto>();
            foreach (TransportUnit transportUnit in transportUnits)
            {
                TransportUnitsDto.Add(transportUnit.ToTransportUnitDto());
            }
            return Ok(TransportUnitsDto);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var transportUnits = _transportUnitRepo.GetAll(query);
            List<TransportUnitDto> transportUnitDto = new List<TransportUnitDto>();
            foreach (TransportUnit transportUnit in transportUnits)
            {
                transportUnitDto.Add(transportUnit.ToTransportUnitDto());
            }
            return Ok(transportUnitDto);
        }

        private IActionResult CheckTUExist(TransportUnit transportUnit)
        {
            if (transportUnit == null || transportUnit.DateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(transportUnit.ToTransportUnitDto());
        }

        private List<TransportUnitDto> ListTransportUnitToTransportUnitDto(List<TransportUnit> transportUnits)
        {
            List<TransportUnitDto> transportUnitDtos = new List<TransportUnitDto>();
            foreach (TransportUnit transportUnit in transportUnits)
            {
                transportUnitDtos.Add(transportUnit.ToTransportUnitDto());
            }
            return transportUnitDtos;
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var transportUnit = _transportUnitRepo.GetById(id);
            if(transportUnit == null)
            {
                return NotFound();
            }
            return CheckTUExist(transportUnit);
        }
        [HttpGet("order/{id}")]
        public IActionResult GetByOrderId([FromRoute] int id)
        {
            var transportUnit = _transportUnitRepo.GetByOrderId(id);
            return Ok(ListTransportUnitToTransportUnitDto(transportUnit));
        }
        [HttpGet("truck/{id}")]
        public IActionResult GetByTruckId([FromRoute] int id)
        {
            var transportUnit = _transportUnitRepo.GetByTruckId(id);
            return Ok(ListTransportUnitToTransportUnitDto(transportUnit));
        }
        [HttpGet("driver/{id}")]
        public IActionResult GetByDrierId([FromRoute] int id)
        {
            var transportUnit = _transportUnitRepo.GetByDriverId(id);
            return Ok(ListTransportUnitToTransportUnitDto(transportUnit));
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus([FromRoute] int id, [FromBody] UpdateCreateTransportUnitRequestDto transportUnitDto)
        {
            TransportUnit transportUnit = _transportUnitRepo.Update(id, transportUnitDto);
            if (transportUnit == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] UpdateCreateTransportUnitRequestDto transportUnitDto)
        {
            var transportUnitModel = transportUnitDto.ToTransportUnitFromCreateUpdateDto();
            if (_transportUnitRepo.Create(transportUnitModel) == null)
                return NotFound("Driver or truck or order with requested id not found.");
            return CreatedAtAction(nameof(GetById), new { id = transportUnitModel.id }, transportUnitModel.ToTransportUnitDto());
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            TransportUnit driver = _transportUnitRepo.Delete(id);
            if (driver == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
