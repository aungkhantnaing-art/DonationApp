using Microsoft.EntityFrameworkCore;
using DonationApp.Models;

namespace DonationApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Donation> Donations { get; set; }
    }
}