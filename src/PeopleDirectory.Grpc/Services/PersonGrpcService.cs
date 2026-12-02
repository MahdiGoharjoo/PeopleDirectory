using Grpc.Core;
using PeopleDirectory.Application.Interfaces;

namespace PeopleDirectory.Grpc.Services;

public class PersonGrpcService : PersonService.PersonServiceBase
{
    private readonly IPersonRepository _personRepository;

    public PersonGrpcService(IPersonRepository personRepository)
    {
        _personRepository = personRepository;
    }
    // Add
    public override async Task<PersonResponse> CreatePerson(
        CreatePersonRequest request,
        ServerCallContext context)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "First name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "Last name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.NationalCode))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "National code is required."));
        }


        var birthDate = request.BirthDate.ToDateTime();


        if (birthDate > DateTime.UtcNow)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Birth date cannot be in the future."));
        }

        // Check duplicate national code
        var nationalCode = request.NationalCode.Trim();
        var nationalCodeExists = await _personRepository
            .ExistsByNationalCodeAsync(
                nationalCode,
                null,
                context.CancellationToken);

        if (nationalCodeExists)
        {
            throw new RpcException(
                new Status(StatusCode.AlreadyExists, "National code already exists."));
        }

        // Create Person entity
        var person = new PeopleDirectory.Domain.Entities.Person
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            NationalCode = nationalCode,
            BirthDate = birthDate
        };

        // Save to database
        var createdPerson = await _personRepository.AddAsync(
            person,
            context.CancellationToken);

        // Return response
        return new PersonResponse
        {
            Id = createdPerson.Id,
            FirstName = createdPerson.FirstName,
            LastName = createdPerson.LastName,
            NationalCode = createdPerson.NationalCode,
            BirthDate = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(createdPerson.BirthDate.ToUniversalTime())
        };

    }

    // Find
    public override async Task<PersonResponse> GetPerson(
        GetPersonRequest request,
        ServerCallContext context)
    {
        if (request.Id <= 0)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Person ID must be greater than zero."));
        }

        var person = await _personRepository.GetByIdAsync(
            request.Id,
            context.CancellationToken);

        if (person is null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Person not found."));
        }

        return new PersonResponse
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName,
            NationalCode = person.NationalCode,
            BirthDate = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(person.BirthDate.ToUniversalTime())
        };
    }

    // Update
    public override async Task<PersonResponse> UpdatePerson(
        UpdatePersonRequest request,
        ServerCallContext context)
    {
        if (request.Id <= 0)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Person ID must be greater than zero."));
        }

        if (string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "First name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "Last name is required."));
        }

        if (string.IsNullOrWhiteSpace(request.NationalCode))
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "National code is required."));
        }
        var birthDate = request.BirthDate.ToDateTime();

        if (birthDate > DateTime.UtcNow)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Birth date cannot be in the future."));
        }
        var nationalCode = request.NationalCode.Trim();
        var nationalCodeExists = await _personRepository
            .ExistsByNationalCodeAsync(
                nationalCode,
                request.Id,
                context.CancellationToken);

        if (nationalCodeExists)
        {
            throw new RpcException(
                new Status(StatusCode.AlreadyExists, "National code already exists."));
        }

        var person = new PeopleDirectory.Domain.Entities.Person
        {
            Id = request.Id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            NationalCode = nationalCode,
            BirthDate = birthDate
        };

        var updatedPerson = await _personRepository.UpdateAsync(
            person,
            context.CancellationToken);

        if (updatedPerson is null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, "Person not found."));
        }

        return new PersonResponse
        {
            Id = updatedPerson.Id,
            FirstName = updatedPerson.FirstName,
            LastName = updatedPerson.LastName,
            NationalCode = updatedPerson.NationalCode,
            BirthDate = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(updatedPerson.BirthDate.ToUniversalTime())
        };
    }


    // Delete
    public override async Task<DeletePersonResponse> DeletePerson(
        DeletePersonRequest request,
        ServerCallContext context)
    {
        if (request.Id <= 0)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Person ID must be greater than zero."));
        }

        var deleted = await _personRepository.DeleteAsync(
            request.Id,
            context.CancellationToken);

        if (!deleted)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, "Person not found."));
        }

        return new DeletePersonResponse
        {
            Success = true
        };
    }

}
