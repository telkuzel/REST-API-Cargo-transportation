using Microsoft.EntityFrameworkCore;
using CargoTransportation.Models;

namespace CargoTransportation.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            
        }

        public DbSet<Driver> drivers { get; set; }
        public DbSet<Truck> trucks { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Cargo> cargos { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<TransportUnit> transportUnits { get; set; }
    }
}
