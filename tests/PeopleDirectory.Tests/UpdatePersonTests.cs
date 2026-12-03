
using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using Xunit;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Domain.Entities;
using PeopleDirectory.Grpc;
using PeopleDirectory.Grpc.Services;
using Google.Protobuf.WellKnownTypes;

namespace PeopleDirectory.Tests;

public class UpdatePersonTests
{
    private static ServerCallContext CreateContext()
    {
        return TestServerCallContext.Create(
            method: "UpdatePerson",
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
    public async Task UpdatePerson_ExistingPerson_ReturnsUpdatedPerson()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.ExistsByNationalCodeAsync(
                "0012345678",
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        repositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Person>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Person person, CancellationToken _) => person);

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new UpdatePersonRequest
        {
            Id = 1,
            FirstName = "Ali",
            LastName = "Mohammadi",
            NationalCode = "0012345678",
            BirthDate = Timestamp.FromDateTime(
                DateTime.UtcNow.AddYears(-25))
        };

        // Act
        var response = await service.UpdatePerson(request, CreateContext());

        // Assert
        Assert.Equal(1, response.Id);
        Assert.Equal("Ali", response.FirstName);
        Assert.Equal("Mohammadi", response.LastName);
        Assert.Equal("0012345678", response.NationalCode);
    }

    [Fact]
    public async Task UpdatePerson_NonExistingPerson_ThrowsNotFound()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.ExistsByNationalCodeAsync(
                "0012345678",
                99,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        repositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Person>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Person?)null);

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new UpdatePersonRequest
        {
            Id = 99,
            FirstName = "Ali",
            LastName = "Ahmadi",
            NationalCode = "0012345678",
            BirthDate = Timestamp.FromDateTime(
                DateTime.UtcNow.AddYears(-25))
        };

        // Act
        var exception = await Assert.ThrowsAsync<RpcException>(
            () => service.UpdatePerson(request, CreateContext()));

        // Assert
        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
    }
}
