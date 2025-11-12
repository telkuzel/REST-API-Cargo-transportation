using CargoTransportation.Dtos.Account;
using CargoTransportation.Models;

namespace CargoTransportation.Mappers
{
    public static class AccountMappers
    {
        public static AccountDto ToAccountDto(this Account account)
        {
            return new AccountDto
            {
                id = account.id,
                login = account.login,
                status = account.status
            };
        }

        public static Account ToAccountFromCreateDto(this CreateAccountRequesDto account)
        {
            return new Account
            {
                login = account.login,
                status = account.status,
                password = account.password
            };
        }

        //public static Account ToAccountFromCheck(this CheckAccountDto accountDto)
        //{
        //    return new Account
        //    {
        //        login = accountDto.login,
        //        password = accountDto.password
        //    };
        //}
    }
}
