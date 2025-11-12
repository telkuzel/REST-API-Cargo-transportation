using CargoTransportation.Data;
using CargoTransportation.Dtos.Account;
using CargoTransportation.Interfaces;
using CargoTransportation.Models;
using CargoTransportation.Queryes;

namespace CargoTransportation.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDBContext _context;
        private readonly IDriverRepository _driverRepository;
        public AccountRepository(AppDBContext appDBContext, IDriverRepository driverRepository)
        {
            _context = appDBContext;
            _driverRepository = driverRepository;
        }

        public Account? Check(CheckAccountDto accountDto)
        {
            Account account = _context.accounts.Where(item => item.login == accountDto.login
                && item.password == accountDto.password 
                && item.dateDelete == DateTime.MinValue).FirstOrDefault();
            return account;
        }

        public Account Create(Account accountModel)
        {
            Account account = _context.accounts.FirstOrDefault(x => x.login == accountModel.login);
            if(account != null)
            {
                return null;
            }
            _context.accounts.Add(accountModel);
            _context.SaveChanges();
            return accountModel;
        }

        public Account? Delete(int id)
        {
            Account existingAccount = _context.accounts.FirstOrDefault(x => x.id == id);
            if (existingAccount == null || existingAccount.dateDelete != DateTime.MinValue)
            {
                return null;
            }
            existingAccount.dateDelete = DateTime.Now;
            Driver driver = _context.drivers.FirstOrDefault(x => x.idAccount == id);
            if (driver != null)
            {
                TransportUnit tu = _context.transportUnits.FirstOrDefault(x => x.idDriver == driver.id);
                //    driver.DateDelete = DateTime.Now;
                _driverRepository.Delete(driver.id);
                if(tu != null)
                {
                    tu.DateDelete = DateTime.Now;
                }
            }
            _context.SaveChanges();
            return existingAccount;
        }

        public List<Account> GetAll(QueryObject query)
        {
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return _context.accounts.Where(item => item.dateDelete == DateTime.MinValue).
                Skip(skipNumber).Take(query.PageSize).ToList();
        }

        public List<Account> GetAll()
        {
            return _context.accounts.Where(item => item.dateDelete == DateTime.MinValue).ToList();
        }

        public Account? GetById(int id)
        {
            return _context.accounts.Find(id);
        }

        public Account? Update(int id, UpdateAccountRequestDto accountDto)
        {
            Account existingAccount = _context.accounts.FirstOrDefault(x => x.id == id);
            if (existingAccount == null)
            {
                return null;
            }
            existingAccount.login = accountDto.login ?? existingAccount.login;
            existingAccount.password = accountDto.password ?? existingAccount.password;
            existingAccount.status = accountDto.status ?? existingAccount.status;
            _context.SaveChanges();
            return existingAccount;
        }
    }
}
