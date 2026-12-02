using PeopleDirectory.Domain.Entities;

namespace PeopleDirectory.Application.Interfaces;

public interface IPersonRepository
{
    Task<Person> AddAsync(
        Person person,
        CancellationToken cancellationToken);

    Task<Person?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Person?> UpdateAsync(
        Person person,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken);

    Task<bool> ExistsByNationalCodeAsync(
        string nationalCode,
        int? exceptId,
        CancellationToken cancellationToken);
}
