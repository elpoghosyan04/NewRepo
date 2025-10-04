using Microsoft.EntityFrameworkCore;
using UserManagement.Models;

namespace UserManagement.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


    public DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        modelBuilder.Entity<User>(eb =>
        {
            eb.HasKey(u => u.Id);
            eb.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            eb.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            eb.Property(u => u.Email).HasMaxLength(200).IsRequired();
            eb.Property(u => u.Phone).HasMaxLength(20);
            eb.Property(u => u.Address).HasMaxLength(500);
            eb.Property(u => u.Gender).HasDefaultValue(Gender.Unknown);      
        });
    }
}

