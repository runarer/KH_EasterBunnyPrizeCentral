
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class PrizesEndpoints
{
    public static void MapPrizesEndpoints(this WebApplication app)
    {
        app.MapGet("/api/prizes", (string? status, string? q) =>
        {

        });

        app.MapGet("/api/prizes/{id}", (int id) =>
        {

        });

        app.MapPost("/api/prizes", (CreatePrizeRequest prize) =>
        {

        });

        app.MapPut("/api/prizes/{id}", (int id, UpdatePrizeRequest prize) =>
        {

        });

        app.MapDelete("/api/prizes/{id}/assign", (int id) =>
        {

        });

        app.MapPost("/api/prizes/{id}/collect", (int id) =>
        {

        });
    }
}
