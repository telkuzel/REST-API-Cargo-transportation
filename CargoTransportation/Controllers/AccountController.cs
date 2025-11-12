using CargoTransportation.Data;
using CargoTransportation.Dtos.Account;
using CargoTransportation.Mappers;
using CargoTransportation.Models;
using CargoTransportation.Queryes;
using CargoTransportation.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CargoTransportation.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly IAccountRepository _accountRepo;
        public AccountController(IAccountRepository accoutRepo)
        {
            _accountRepo = accoutRepo;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var acconts = _accountRepo.GetAll();
            List<AccountDto> accountsDto = new List<AccountDto>();
            foreach (Account account in acconts)
            {
                accountsDto.Add(account.ToAccountDto());
            }
            return Ok(accountsDto);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] QueryObject query)
        {
            var accoutns = _accountRepo.GetAll(query);
            List<AccountDto> accountsDto = new List<AccountDto>();
            foreach (Account account in accoutns)
            {
                accountsDto.Add(account.ToAccountDto());
            }
            return Ok(accountsDto);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var account = _accountRepo.GetById(id);
            if (account == null || account.dateDelete != DateTime.MinValue)
            {
                return NotFound();
            }
            return Ok(account.ToAccountDto());
        }

        [HttpPost("check")]
        public IActionResult CheckAccount([FromBody] CheckAccountDto accountDto)
        {
            var account = _accountRepo.Check(accountDto);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account.ToAccountDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus([FromRoute] int id,[FromBody] UpdateAccountRequestDto accountDto)
        {
            Account account = _accountRepo.Update(id, accountDto);
            if(account == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateAccountRequesDto accountDto)
        {
            var accountModel = _accountRepo.Create(accountDto.ToAccountFromCreateDto());
            if(accountModel == null)
            {
                return BadRequest("account with this login is already exist/");
            }
            return CreatedAtAction(nameof(GetById), new { id = accountModel.id }, accountModel.ToAccountDto());
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var account = _accountRepo.Delete(id);
            if(account == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
