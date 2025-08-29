using MediatR;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Cqrs.Api.Data;
using StudentManagement.Cqrs.Api.Repository;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(s =>
{
    var accountEndpoint = builder.Configuration["CosmosDb:AccountEndpoint"];
    var accountKey = builder.Configuration["CosmosDb:AccountKey"];

    var options = new Microsoft.Azure.Cosmos.CosmosClientOptions
    {
        HttpClientFactory = () =>
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (req, cert, chain, errors) => true
            };
            return new HttpClient(handler);
        }
    };

    return new Microsoft.Azure.Cosmos.CosmosClient(accountEndpoint, accountKey, options);
});
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddMediatR(typeof(Program).Assembly);
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
