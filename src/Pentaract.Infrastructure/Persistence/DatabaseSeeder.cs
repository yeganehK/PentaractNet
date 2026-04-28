using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;
using Pentaract.Domain.ValueObjects;

namespace Pentaract.Infrastructure.Persistence;

public class DatabaseSeeder(
    PentaractDbContext db,
    IPasswordHasher passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync(string superuserEmail, string superuserPassword)
    {
        // Apply migrations
        await db.Database.MigrateAsync();

        // Seed superuser if not exists
        var exists = await db.Users.AnyAsync(u => u.Email == superuserEmail);
        if (!exists)
        {
            var email = Email.Create(superuserEmail);
            var hash = HashedPassword.FromHash(passwordHasher.Hash(superuserPassword));
            var user = User.Create(email, hash);
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();
            logger.LogInformation("Superuser '{Email}' created.", superuserEmail);
        }
        else
        {
            logger.LogInformation("Superuser '{Email}' already exists.", superuserEmail);
        }
    }
}
