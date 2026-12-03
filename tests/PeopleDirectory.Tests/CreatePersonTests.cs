using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using Xunit;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Grpc;
using PeopleDirectory.Grpc.Services;

namespace PeopleDirectory.Tests;

public class CreatePersonTests
{
    [Fact]
    public async Task CreatePerson_EmptyFirstName_ThrowsInvalidArgument()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        var service = new PersonGrpcService(repositoryMock.Object);

        var context = TestServerCallContext.Create(
            method: "CreatePerson",
            host: "localhost",
            deadline: DateTime.UtcNow.AddMinutes(1),
            requestHeaders: new Metadata(),
            cancellationToken: CancellationToken.None,
            peer: "localhost",
            authContext: null,
            contextPropagationToken: null,
           writeHeadersFunc: _ => Task.CompletedTask,
            writeOptionsGetter: () => new WriteOptions(),
            writeOptionsSetter: _ => { });

        var request = new CreatePersonRequest
        {
            FirstName = "",
            LastName = "Ahmadi",
            NationalCode = "0012345678"
        };

        // Act
        var exception = await Assert.ThrowsAsync<RpcException>(
            () => service.CreatePerson(request, context));

        // Assert
        Assert.Equal(StatusCode.InvalidArgument, exception.StatusCode);
    }
    [Fact]
    public async Task CreatePerson_DuplicateNationalCode_ThrowsAlreadyExists()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.ExistsByNationalCodeAsync(
                "0012345678",
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new PersonGrpcService(repositoryMock.Object);

        var context = TestServerCallContext.Create(
            method: "CreatePerson",
            host: "localhost",
            deadline: DateTime.UtcNow.AddMinutes(1),
            requestHeaders: new Metadata(),
            cancellationToken: CancellationToken.None,
            peer: "localhost",
            authContext: null,
            contextPropagationToken: null,
            writeHeadersFunc: _ => Task.CompletedTask,
            writeOptionsGetter: () => new WriteOptions(),
            writeOptionsSetter: _ => { });

        var request = new CreatePersonRequest
        {
            FirstName = "Ali",
            LastName = "Ahmadi",
            NationalCode = "0012345678",
            BirthDate = Google.Protobuf.WellKnownTypes.Timestamp
        .FromDateTime(DateTime.UtcNow.AddYears(-20))
        };

        // Act
        var exception = await Assert.ThrowsAsync<RpcException>(
            () => service.CreatePerson(request, context));

        // Assert
        Assert.Equal(StatusCode.AlreadyExists, exception.StatusCode);
    }

    [Fact]
    public async Task CreatePerson_ValidRequest_ReturnsCreatedPerson()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.ExistsByNationalCodeAsync(
                "0012345678",
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        repositoryMock
            .Setup(r => r.AddAsync(
                It.IsAny<PeopleDirectory.Domain.Entities.Person>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PeopleDirectory.Domain.Entities.Person person,
                CancellationToken _) =>
            {
                person.Id = 1;
                return person;
            });

        var service = new PersonGrpcService(repositoryMock.Object);

        var context = TestServerCallContext.Create(
            method: "CreatePerson",
            host: "localhost",
            deadline: DateTime.UtcNow.AddMinutes(1),
            requestHeaders: new Metadata(),
            cancellationToken: CancellationToken.None,
            peer: "localhost",
            authContext: null,
            contextPropagationToken: null,
            writeHeadersFunc: _ => Task.CompletedTask,
            writeOptionsGetter: () => new WriteOptions(),
            writeOptionsSetter: _ => { });

        var request = new CreatePersonRequest
        {
            FirstName = "Ali",
            LastName = "Ahmadi",
            NationalCode = "0012345678",
            BirthDate = Google.Protobuf.WellKnownTypes.Timestamp
                .FromDateTime(DateTime.UtcNow.AddYears(-20))
        };

        // Act
        var response = await service.CreatePerson(request, context);

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("Ali", response.FirstName);
        Assert.Equal("Ahmadi", response.LastName);
        Assert.Equal("0012345678", response.NationalCode);
    }

}