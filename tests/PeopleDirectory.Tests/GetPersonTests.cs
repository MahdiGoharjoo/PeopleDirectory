
using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using Xunit;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Domain.Entities;
using PeopleDirectory.Grpc;
using PeopleDirectory.Grpc.Services;

namespace PeopleDirectory.Tests;

public class GetPersonTests
{
    private static ServerCallContext CreateContext()
    {
        return TestServerCallContext.Create(
            method: "GetPerson",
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
    }

    [Fact]
    public async Task GetPerson_ExistingPerson_ReturnsPerson()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Person
            {
                Id = 1,
                FirstName = "Ali",
                LastName = "Ahmadi",
                NationalCode = "0012345678",
                BirthDate = new DateTime(2000, 1, 1)
            });

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new GetPersonRequest { Id = 1 };

        // Act
        var response = await service.GetPerson(request, CreateContext());

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("Ali", response.FirstName);
        Assert.Equal("Ahmadi", response.LastName);
        Assert.Equal("0012345678", response.NationalCode);
    }

    [Fact]
    public async Task GetPerson_NonExistingPerson_ThrowsNotFound()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Person?)null);

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new GetPersonRequest { Id = 99 };

        // Act
        var exception = await Assert.ThrowsAsync<RpcException>(
            () => service.GetPerson(request, CreateContext()));

        // Assert
        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
    }
}
