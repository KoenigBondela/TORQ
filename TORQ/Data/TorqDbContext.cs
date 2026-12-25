using System.IO;
using Microsoft.EntityFrameworkCore;
using TORQ.Models;

namespace TORQ.Data;

/// <summary>
/// EF Core database context for the TORQ SQLite database.
/// </summary>
public class TorqDbContext : DbContext
{
    public static string DatabasePath { get; } = Path.Combine(AppContext.BaseDirectory, "TORQ.db");

    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<RepairWork> RepairWorks => Set<RepairWork>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RepairOrder>(entity =>
        {
            entity.ToTable("RepairOrders");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(32);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.Property(e => e.FaultDescription).IsRequired();
            entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(64);

            entity.HasOne(e => e.Client)
                .WithMany()
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Vehicle)
                .WithMany()
                .HasForeignKey(e => e.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Mechanic)
                .WithMany()
                .HasForeignKey(e => e.MechanicId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Works)
                .WithOne()
                .HasForeignKey(w => w.RepairOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RepairWork>(entity =>
        {
            entity.ToTable("RepairWorks");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BrandModel).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Vin).HasMaxLength(64);
            entity.Property(e => e.LicensePlate).HasMaxLength(32);

            entity.HasOne<Client>()
                .WithMany()
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Mechanic>(entity =>
        {
            entity.ToTable("Mechanics");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Specialization).HasMaxLength(200);
        });
    }
}
