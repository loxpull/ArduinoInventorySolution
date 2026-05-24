using ArduinoInventory.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ArduinoInventory.Data.Context;

/// <summary>
/// Контекст базы данных.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    /// <summary>
    /// Преподаватели.
    /// </summary>
    public DbSet<Teacher> Teachers => Set<Teacher>();

    /// <summary>
    /// Наборы.
    /// </summary>
    public DbSet<ArduinoKit> Kits => Set<ArduinoKit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("teachers");

            entity.HasKey(x => x.TeacherId);

            entity.Property(x => x.TeacherId)
                .HasColumnName("teacher_id");

            entity.Property(x => x.FullName)
                .HasColumnName("full_name");

            entity.Property(x => x.Classroom)
                .HasColumnName("classroom");

            entity.Property(x => x.WorkDay)
                .HasColumnName("work_day");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at");
        });

        modelBuilder.Entity<ArduinoKit>(entity =>
        {
            entity.ToTable("arduino_kits");

            entity.HasKey(x => x.KitId);

            entity.Property(x => x.KitId)
                .HasColumnName("kit_id");

            entity.Property(x => x.InventoryNumber)
                .HasColumnName("inventory_number");

            entity.Property(x => x.KitType)
                .HasColumnName("kit_type");

            entity.Property(x => x.Price)
                .HasColumnName("price");

            entity.Property(x => x.Location)
                .HasColumnName("location");

            entity.Property(x => x.TeacherId)
                .HasColumnName("teacher_id");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at");

            entity.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at");

            // Игнорируем IsNew при маппинге в БД
            entity.Ignore(x => x.IsNew);

            entity.HasOne(x => x.Teacher)
                .WithMany(x => x.Kits)
                .HasForeignKey(x => x.TeacherId);
        });
    }
}