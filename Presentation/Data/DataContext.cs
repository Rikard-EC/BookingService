using Microsoft.EntityFrameworkCore;
using Presentation.Data.Entities;

namespace Presentation.Data
{
    public class DataContext(DbContextOptions option) : DbContext(option)
    {
        public DbSet<BookingEntity> Bookings { get; set; }
        public DbSet<BookingOwnerEntity> BookingOwners { get; set; }
        public DbSet<BookingAddressEntity> BookingAddresses { get; set; }
    }
}
