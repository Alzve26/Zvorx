using Microsoft.EntityFrameworkCore;
using Zvorx.Domain.Entities;

namespace Zvorx.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Client> Clients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Конфигурация Vehicle
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.LicensePlate).IsRequired().HasMaxLength(20);
            entity.Property(v => v.Model).IsRequired().HasMaxLength(100);
            entity.Property(v => v.Capacity).HasPrecision(10, 2);
            entity.Property(v => v.Volume).HasPrecision(10, 2);
        });

        // Конфигурация Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.RouteFrom).IsRequired().HasMaxLength(200);
            entity.Property(o => o.RouteTo).IsRequired().HasMaxLength(200);
            entity.Property(o => o.Price).HasPrecision(12, 2);
            entity.Property(o => o.Weight).HasPrecision(8, 2);
            entity.Property(o => o.CargoVolume).HasPrecision(8, 2);

            // Связи
            entity.HasOne(o => o.Vehicle)
                  .WithMany(v => v.Orders)
                  .HasForeignKey(o => o.VehicleId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(o => o.Client)
                  .WithMany(c => c.Orders)
                  .HasForeignKey(o => o.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Конфигурация Driver
        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.FullName).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Phone).HasMaxLength(20);
            entity.Property(d => d.Email).HasMaxLength(100);
            entity.Property(d => d.DriverLicense).HasMaxLength(50);
        });

        // Конфигурация Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Title).IsRequired().HasMaxLength(200);
            entity.Property(c => c.ContactPerson).HasMaxLength(200);
            entity.Property(c => c.Phone).HasMaxLength(20);
            entity.Property(c => c.Email).HasMaxLength(100);
            entity.Property(c => c.INN).HasMaxLength(20);
        });

        // Связь многие-ко-многим Vehicle-Driver
        modelBuilder.Entity<Vehicle>()
            .HasMany(v => v.Drivers)
            .WithMany(d => d.Vehicles)
            .UsingEntity<Dictionary<string, object>>(
                "VehicleDrivers",
                j => j.HasOne<Driver>().WithMany().HasForeignKey("DriverId"),
                j => j.HasOne<Vehicle>().WithMany().HasForeignKey("VehicleId"),
                j =>
                {
                    j.HasKey("VehicleId", "DriverId");
                    j.ToTable("VehicleDrivers");
                });
    }
}