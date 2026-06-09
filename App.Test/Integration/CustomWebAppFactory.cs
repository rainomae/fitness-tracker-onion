using App.DAL.EF;
using App.DAL.EF.Seeding;
using App.Domain.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace App.Test.Integration;

public class CustomWebAppFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"test-{Guid.NewGuid():N}";
    private SqliteConnection? _keepAliveConnection;
    private string ConnectionString => $"DataSource=file:{_dbName}?mode=memory&cache=shared";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("JWT:Key", "FitnessTrackerSuperSecretKey1234567890ABCDEF");
        builder.UseSetting("JWT:Issuer", "fitness-tracker.local");
        builder.UseSetting("JWT:Audience", "fitness-tracker.local");
        builder.UseSetting("JWT:ExpiresInSeconds", "1800");
        builder.UseSetting("LangStrDefaultCulture", "en");
        builder.UseSetting("SupportedCultures:0", "en");
        builder.UseSetting("SupportedCultures:1", "et");
        builder.UseSetting("DataInitialization:DropDatabase", "false");
        builder.UseSetting("DataInitialization:MigrateDatabase", "false");
        builder.UseSetting("DataInitialization:SeedIdentity", "false");
        builder.UseSetting("DataInitialization:SeedData", "false");

        builder.ConfigureServices(services =>
        {
            // Remove the DbContext options configuration registered by AddDbContext in Program.cs
            var optionsConfig = services.SingleOrDefault(
                d => d.ServiceType == typeof(IDbContextOptionsConfiguration<AppDbContext>));
            if (optionsConfig != null) services.Remove(optionsConfig);

            // Remove the DbContext registration itself
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(AppDbContext));
            if (dbContextDescriptor != null) services.Remove(dbContextDescriptor);

            // Open a keep-alive connection so the named in-memory SQLite DB persists
            _keepAliveConnection = new SqliteConnection(ConnectionString);
            _keepAliveConnection.Open();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite(ConnectionString);
                options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
            });

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<CustomWebAppFactory>>();

            db.Database.EnsureCreated();

            try
            {
                AppDataInit.SeedIdentity(userManager, roleManager);
                AppDataInit.SeedAppData(db);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Seeding error: {Message}", ex.Message);
            }
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _keepAliveConnection?.Dispose();
            _keepAliveConnection = null;
        }
        base.Dispose(disposing);
    }
}
