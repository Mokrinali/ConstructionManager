using ConstructionManager.API.Models;
using ConstructionManager.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ConstructionManager.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<EquipmentLog> EquipmentLogs => Set<EquipmentLog>();
    public DbSet<WorkType> WorkTypes => Set<WorkType>();
    public DbSet<TripLog> TripLogs => Set<TripLog>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Role).HasDefaultValue("admin");
        });

        modelBuilder.Entity<Contractor>(e =>
        {
            e.HasIndex(c => c.Code).IsUnique();
            e.Property(c => c.Type).HasConversion<string>();
            e.Property(c => c.Mode).HasConversion<string>();
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.HasIndex(em => em.PersonalId).IsUnique();
            e.Property(em => em.EmploymentType).HasConversion<string>();
        });

        modelBuilder.Entity<TripLog>(e =>
        {
            e.HasIndex(t => new { t.ContractorId, t.WorkTypeId, t.Date }).IsUnique();
        });

        modelBuilder.Entity<AttendanceLog>(e =>
        {
            e.HasIndex(a => new { a.EmployeeId, a.Date }).IsUnique();
        });
    }
}
