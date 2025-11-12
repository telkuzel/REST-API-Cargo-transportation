using CargoTransportation.Dtos.Driver;
using CargoTransportation.Models;

namespace CargoTransportation.Mappers
{
    public static class DriverMappers
    {
        public static DriverDto ToDriverDto(this Driver driverModel)
        {
            return new DriverDto
            {
                id = driverModel.id,
                name = driverModel.name,
                surname = driverModel.surname,
                midlename = driverModel.midlename,
                phoneNumber = driverModel.phoneNumber,
                isCanWork = driverModel.isCanWork,
                isOnOrder = driverModel.isOnOrder,
                LicenseCategory = driverModel.LicenseCategory,
                driveExperience = driverModel.driveExperience,
                idAccount = driverModel.idAccount,
            };
        }

        public static Driver ToDriverFromCreateDto(this CreateDriverRequestDto driverDto)
        {
            return new Driver
            {
                name = driverDto.name,
                surname = driverDto.surname,
                midlename = driverDto.midlename,
                phoneNumber = driverDto.phoneNumber,
                isCanWork = driverDto.isCanWork,
                idAccount = driverDto.idAccount,
                LicenseCategory = driverDto.LicenseCategory,
                driveExperience = driverDto.driveExperience,
            };
        }

        public static Driver ToDriverFromUpdateDto(this UpdateDriverRequestDto driverDto)
        {
            return new Driver
            {
                name = driverDto.name,
                surname = driverDto.surname,
                midlename = driverDto.midlename,
                phoneNumber = driverDto.phoneNumber,
                LicenseCategory = driverDto.LicenseCategory,
                driveExperience = driverDto.driveExperience ?? 0,
            };
        }

        public static Driver ToDriverFromUpdateStatusDto(this UpdateDriverStatusRequestDto driverDto)
        {
            return new Driver
            {
                isCanWork = driverDto.isCanWork
            };
        }
    }
}
