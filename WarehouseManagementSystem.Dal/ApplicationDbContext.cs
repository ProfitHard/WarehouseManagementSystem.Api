using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Resource> Resources { get; set; }
        public DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Balance> Balances { get; set; }
        public DbSet<InboundDocument> InboundDocuments { get; set; }
        public DbSet<InboundResource> InboundResources { get; set; }
        public DbSet<OutboundDocument> OutboundDocuments { get; set; }
        public DbSet<OutboundResource> OutboundResources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка связей и дополнительных ограничений (если нужно)
            modelBuilder.Entity<Balance>()
                .HasIndex(b => new { b.ResourceId, b.UnitOfMeasureId })
                .IsUnique(); // Уникальный индекс по ResourceId и UnitOfMeasureId

            // Установка начального значения для State (если нужно)
            modelBuilder.Entity<Resource>()
                .Property(r => r.State)
                .HasDefaultValue(0); // Active by default

            modelBuilder.Entity<UnitOfMeasure>()
                .Property(u => u.State)
                .HasDefaultValue(0); // Active by default

            modelBuilder.Entity<Customer>()
                .Property(c => c.State)
                .HasDefaultValue(0); // Active by default

 //           modelBuilder.Entity<OutboundDocument>()
    //            .Property(o => o.State)
    //            .HasDefaultValue(0); // New by default

            modelBuilder.Entity<OutboundDocument>()
    .Property(e => e.State)
    .HasConversion<int>() // Указываем, что enum хранится как int
    .HasDefaultValue(OutboundDocumentState.New); // Указываем значение по умолчанию
        }
    }
}