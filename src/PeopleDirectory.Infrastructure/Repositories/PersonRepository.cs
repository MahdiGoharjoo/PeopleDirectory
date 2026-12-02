using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Domain.Entities;
using PeopleDirectory.Infrastructure.Persistence;

namespace PeopleDirectory.Infrastructure.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly ApplicationDbContext _context;

    public PersonRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Person> AddAsync(
        Person person,
        CancellationToken cancellationToken)
    {
        await _context.Persons.AddAsync(person, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return person;
    }

    public async Task<Person?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Persons
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }

    public async Task<Person?> UpdateAsync(
        Person person,
        CancellationToken cancellationToken)
    {
        var existingPerson = await _context.Persons
            .FirstOrDefaultAsync(
                p => p.Id == person.Id,
                cancellationToken);

        if (existingPerson is null)
        {
            return null;
        }

        existingPerson.FirstName = person.FirstName;
        existingPerson.LastName = person.LastName;
        existingPerson.NationalCode = person.NationalCode;
        existingPerson.BirthDate = person.BirthDate;

        await _context.SaveChangesAsync(cancellationToken);

        return existingPerson;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var person = await _context.Persons
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (person is null)
        {
            return false;
        }

        _context.Persons.Remove(person);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ExistsByNationalCodeAsync(
        string nationalCode,
        int? exceptId,
        CancellationToken cancellationToken)
    {
        return await _context.Persons
            .AnyAsync(
                p => p.NationalCode == nationalCode
                    && (!exceptId.HasValue || p.Id != exceptId.Value),
                cancellationToken);
    }
}
