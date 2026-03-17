
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class PrizesEndpoints
{
    public static void MapPrizesEndpoints(this WebApplication app)
    {
        app.MapGet("/api/prizes", (IPrizeCentralService service, string? status, int? participantId, string? q) =>
        {

        });

        app.MapGet("/api/prizes/{id}", (IPrizeCentralService service, int id) =>
        {

        });

        app.MapPost("/api/prizes", (IPrizeCentralService service, CreatePrizeRequest prize) =>
        {

        });

        app.MapPut("/api/prizes/{id}", (IPrizeCentralService service, int id, UpdatePrizeRequest prize) =>
        {

        });

        app.MapDelete("/api/prizes/{id}/assign", (IPrizeCentralService service, int id) =>
        {

        });

        app.MapPost("/api/prizes/{id}/collect", (IPrizeCentralService service, int id) =>
        {

        });
    }

}
