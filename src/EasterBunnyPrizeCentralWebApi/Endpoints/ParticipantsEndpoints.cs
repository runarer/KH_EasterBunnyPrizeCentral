
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class ParticipantsEndpoints
{
    public static void MapParticipantsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/participants", (IPrizeCentralService service, string? city, string? q) =>
        {

        });

        app.MapGet("/api/participants/{id}", (IPrizeCentralService service, int id) =>
        {

        });

        app.MapPost("/api/participants", (IPrizeCentralService service, CreatePartcipantRequest participant) =>
        {

        });

        app.MapPut("/api/participants/{id}", (IPrizeCentralService service, UpdateParticipantRequest participant, int id) =>
        {

        });

        app.MapDelete("/api/paricipants/{id}", (IPrizeCentralService service, int id) =>
        {

        });

        app.MapGet("/api/participants/{id}/prizes", (IPrizeCentralService service, int id) =>
        {

        });
    }
}
