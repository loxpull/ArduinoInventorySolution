using ArduinoInventory.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ArduinoInventory.Data.Factories;

/// <summary>
/// Фабрика контекста.
/// </summary>
public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext
        CreateDbContext(
            string[] args)
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        options.UseNpgsql(
            "Host=localhost;" +
            "Port=5432;" +
            "Database=arduino_inventory;" +
            "Username=postgres;" +
            "Password=1234");

        return new ApplicationDbContext(
            options.Options);
    }
}