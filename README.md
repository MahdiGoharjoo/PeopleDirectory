# PeopleDirectory

A simple person management service built with ASP.NET Core gRPC.

This project was developed as a technical assignment to practice building a CRUD service using gRPC and Protocol Buffers instead of REST.

## Technologies

- C#
- .NET 10
- gRPC
- Protocol Buffers
- Entity Framework Core 10
- SQL Server 2022

## Project Structure

The solution contains four projects:

- **Domain:** Contains the Person entity.
- **Application:** Contains the repository interface.
- **Infrastructure:** Handles database operations using EF Core.
- **Grpc:** Exposes the Person service through gRPC.

## Person Properties

- Id
- FirstName
- LastName
- NationalCode
- BirthDate

## Available Operations

| Method | Description |
|---|---|
| CreatePerson | Add a new person |
| GetPerson | Get a person by ID |
| UpdatePerson | Update an existing person |
| DeletePerson | Delete a person |

## Database

The project uses SQL Server with Entity Framework Core.

The database name is `PeopleDirectoryDb`.

Before running the application, update the connection string in:

`src/PeopleDirectory.Grpc/appsettings.json`

To apply the migrations, install the EF Core CLI tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.14
```

Then run:

```bash
dotnet ef database update --project src/PeopleDirectory.Infrastructure --startup-project src/PeopleDirectory.Grpc
```

## Run the Project

```bash
dotnet restore
dotnet build
dotnet run --project src/PeopleDirectory.Grpc
```

The gRPC service runs at:

`http://localhost:5207`

## Testing

You can test the gRPC methods using Postman.

Import the `person.proto` file located in:

`src/PeopleDirectory.Grpc/Protos/person.proto`

Then select the desired method and send a gRPC request.