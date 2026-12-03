
using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using Xunit;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Grpc;
using PeopleDirectory.Grpc.Services;

namespace PeopleDirectory.Tests;

public class DeletePersonTests
{
    private static ServerCallContext CreateContext()
    {
        return TestServerCallContext.Create(
            method: "DeletePerson",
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
    public async Task DeletePerson_ExistingPerson_ReturnsSuccess()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.DeleteAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new DeletePersonRequest { Id = 1 };

        // Act
        var response = await service.DeletePerson(request, CreateContext());

        // Assert
        Assert.True(response.Success);
    }

    [Fact]
    public async Task DeletePerson_NonExistingPerson_ThrowsNotFound()
    {
        // Arrange
        var repositoryMock = new Mock<IPersonRepository>();

        repositoryMock
            .Setup(r => r.DeleteAsync(
                99,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new PersonGrpcService(repositoryMock.Object);

        var request = new DeletePersonRequest { Id = 99 };

        // Act
        var exception = await Assert.ThrowsAsync<RpcException>(
            () => service.DeletePerson(request, CreateContext()));

        // Assert
        Assert.Equal(StatusCode.NotFound, exception.StatusCode);
    }
}
