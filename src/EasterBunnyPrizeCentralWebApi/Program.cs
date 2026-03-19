using System.Text.Json.Serialization;
using EasterBunnyPrizeCentralWebApi.Endpoints;
using EasterBunnyPrizeCentralWebApi.Exceptions.Handlers;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Repository;
using EasterBunnyPrizeCentralWebApi.Service;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpLogging();
builder.Services.AddOpenApi();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddValidation();
builder.Services.AddHealthChecks();

// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// builder.Services.AddDbContext<FoundItemDbContext>(options => options.UseNpgsql(connectionString), ServiceLifetime.Scoped);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddSingleton<IPrizeCentralRepository, InMemoryRepository>();
builder.Services.AddSingleton<IPrizeCentralService, PrizeCentralService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();

//app.UseHttpsRedirection();

app.MapHealthChecks("/health");

app.UseHttpLogging();

app.MapParticipantsEndpoints();
app.MapPrizesEndpoints();

app.Run();
