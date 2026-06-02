using Backend.Models;
using Backend.Models.Reports;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients => Set<Client>();

        public DbSet<Order> Orders => Set<Order>();

        // Для результатов хранимых процедур
        public DbSet<BirthdayOrdersReport> BirthdayOrdersReports => Set<BirthdayOrdersReport>();

        public DbSet<AverageCheckReport> AverageCheckReports => Set<AverageCheckReport>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Client)
                .HasForeignKey(x => x.ClientId);

            modelBuilder.Entity<Order>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            // Модели для хранимых процедур без первичного ключа
            modelBuilder.Entity<BirthdayOrdersReport>()
                .HasNoKey();

            modelBuilder.Entity<AverageCheckReport>()
                .HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}