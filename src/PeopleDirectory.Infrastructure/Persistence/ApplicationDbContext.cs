
using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Domain.Entities;

namespace PeopleDirectory.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Person> Persons => Set<Person>();
}
