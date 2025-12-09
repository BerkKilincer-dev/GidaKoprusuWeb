using Microsoft.EntityFrameworkCore;
using WEBSERVİSLERİPROJE.Models;

namespace WEBSERVİSLERİPROJE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Donation> Donations { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
