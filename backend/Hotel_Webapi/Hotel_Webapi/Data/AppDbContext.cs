
using Hotel_Webapi.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Webapi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Authentication table
    public DbSet<User> Users => Set<User>();

    // Hotel Management tables
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<RoomType> RoomTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==============================
        // USER CONFIGURATION
        // ==============================

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Email)
                .IsUnique();

            entity.Property(user => user.FullName)
                .HasMaxLength(100);

            entity.Property(user => user.Email)
                .HasMaxLength(256);

            entity.Property(user => user.PhoneNumber)
                .HasMaxLength(20);

            entity.Property(user => user.PasswordHash)
                .IsRequired();
        });

        // ==============================
        // HOTEL CONFIGURATION
        // ==============================

        modelBuilder.Entity<Hotel>()
            .HasKey(h => h.HotelId);

        modelBuilder.Entity<Hotel>()
            .Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(150);

        // ==============================
        // ROOM CONFIGURATION
        // ==============================

        modelBuilder.Entity<Room>()
            .HasKey(r => r.RoomId);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.Hotel)
            .WithMany(h => h.Rooms)
            .HasForeignKey(r => r.HotelId);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.RoomType)
            .WithMany(rt => rt.Rooms)
            .HasForeignKey(r => r.RoomTypeId);

        modelBuilder.Entity<Room>()
            .Property(r => r.PricePerNight)
            .HasPrecision(18, 2);

        // ==============================
        // ROOM TYPE CONFIGURATION
        // ==============================

        modelBuilder.Entity<RoomType>()
            .HasKey(rt => rt.RoomTypeId);

        modelBuilder.Entity<RoomType>()
            .Property(rt => rt.Name)
            .IsRequired()
            .HasMaxLength(100);
    }
}
