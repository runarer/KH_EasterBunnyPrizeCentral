using System.Text.Json.Serialization;
using EasterBunnyPrizeCentralWebApi.Endpoints;
using EasterBunnyPrizeCentralWebApi.Exceptions.Handlers;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Repository;
using EasterBunnyPrizeCentralWebApi.Service;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpLogging();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer(); //For swagger
builder.Services.AddSwaggerGen(); // For swagger


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddValidation();
builder.Services.AddHealthChecks();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PrizeCentralDbContext>(options => options.UseNpgsql(connectionString), ServiceLifetime.Scoped);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddScoped<IPrizeCentralRepository, DatabaseRepository>();
builder.Services.AddScoped<IPrizeCentralService, PrizeCentralService>();


var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
app.MapOpenApi();
app.MapScalarApiReference();
app.UseSwagger(); // For swagger
app.UseSwaggerUI(); // For Swagger
// }

app.UseExceptionHandler();

app.MapHealthChecks("/health");

app.UseHttpLogging();

app.MapParticipantsEndpoints();
app.MapPrizesEndpoints();

app.Run();
