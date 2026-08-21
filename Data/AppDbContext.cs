using HelpdeskIT.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace HelpdeskIT.Api.Data;

public class AppDbContext : DbContext {
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
  }

  public DbSet<User> Users { get; set; } = null!;
  public DbSet<Building> Buildings { get; set; } = null!;
  public DbSet<Room> Rooms { get; set; } = null!;
  public DbSet<Computer> Computers { get; set; } = null!;
  public DbSet<Peripheral> Peripherals { get; set; } = null!;
  public DbSet<NetworkDevice> NetworkDevices { get; set; } = null!;
  public DbSet<AssetHistory> AssetHistories { get; set; } = null!;
  public DbSet<Ticket> Tickets { get; set; } = null!;
  public DbSet<TicketComment> TicketComments { get; set; } = null!;
  public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

  protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) {
    configurationBuilder.Properties<Role>().HaveConversion<string>();
    configurationBuilder.Properties<AssetStatus>().HaveConversion<string>();
    configurationBuilder.Properties<TicketStatus>().HaveConversion<string>();
    configurationBuilder.Properties<TicketPriority>().HaveConversion<string>();
    configurationBuilder.Properties<EntityType>().HaveConversion<string>();
    configurationBuilder.Properties<PeripheralType>().HaveConversion<string>();
    configurationBuilder.Properties<NetworkDeviceType>().HaveConversion<string>();
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    base.OnModelCreating(modelBuilder);

    // Ensure unique constraints match Prisma schema
    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

    modelBuilder.Entity<Computer>()
        .HasIndex(c => c.Hostname)
        .IsUnique();

    modelBuilder.Entity<Peripheral>()
        .HasIndex(p => p.SerialNumber)
        .IsUnique();

    modelBuilder.Entity<NetworkDevice>()
        .HasIndex(nd => nd.Hostname)
        .IsUnique();

    modelBuilder.Entity<NetworkDevice>()
        .HasIndex(nd => nd.SerialNumber)
        .IsUnique();

    modelBuilder.Entity<RefreshToken>()
        .HasIndex(rt => rt.Token)
        .IsUnique();

    // Enforce Restrict / SetNull delete behaviors to match Prisma schema
    modelBuilder.Entity<Computer>()
        .HasOne(c => c.Room)
        .WithMany(r => r.Computers)
        .HasForeignKey(c => c.RoomId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Computer>()
        .HasOne(c => c.Owner)
        .WithMany(u => u.OwnedComputers)
        .HasForeignKey(c => c.OwnerId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Peripheral>()
        .HasOne(p => p.Computer)
        .WithMany(c => c.Peripherals)
        .HasForeignKey(p => p.ComputerId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Peripheral>()
        .HasOne(p => p.Room)
        .WithMany(r => r.Peripherals)
        .HasForeignKey(p => p.RoomId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<NetworkDevice>()
        .HasOne(nd => nd.Room)
        .WithMany(r => r.NetworkDevices)
        .HasForeignKey(nd => nd.RoomId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Ticket>()
        .HasOne(t => t.ReportedBy)
        .WithMany(u => u.ReportedTickets)
        .HasForeignKey(t => t.ReportedById)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Ticket>()
        .HasOne(t => t.AssignedTo)
        .WithMany(u => u.AssignedTickets)
        .HasForeignKey(t => t.AssignedToId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Ticket>()
        .HasOne(t => t.Computer)
        .WithMany(c => c.Tickets)
        .HasForeignKey(t => t.ComputerId)
        .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<TicketComment>()
        .HasOne(tc => tc.Author)
        .WithMany(u => u.TicketComments)
        .HasForeignKey(tc => tc.AuthorId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<AssetHistory>()
        .HasOne(ah => ah.ChangedBy)
        .WithMany(u => u.AssetHistoryLogs)
        .HasForeignKey(ah => ah.ChangedById)
        .OnDelete(DeleteBehavior.Restrict);

    base.OnModelCreating(modelBuilder);
  }
}
