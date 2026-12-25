using HotelManagement.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
    }
}
