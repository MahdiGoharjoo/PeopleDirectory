using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Infrastructure.Persistence;
using PeopleDirectory.Application.Interfaces;
using PeopleDirectory.Infrastructure.Repositories;
using PeopleDirectory.Grpc.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
var app = builder.Build();
app.MapGrpcService<PersonGrpcService>();
// Configure the HTTP request pipeline.

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
