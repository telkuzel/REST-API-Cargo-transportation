using CargoTransportation.Dtos.Account;
using CargoTransportation.Dtos.Driver;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Interfaces
{
    public interface IAccountRepository
    {
        List<Account> GetAll(QueryObject queryObject);
        List<Account> GetAll();
        Account? GetById(int id);
        Account Create(Account accountModel);
        Account? Update(int id, UpdateAccountRequestDto accountDto);
        Account? Delete(int id);
        Account? Check(CheckAccountDto accountDto);
    }
}
