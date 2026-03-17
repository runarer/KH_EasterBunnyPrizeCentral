
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class ParticipantsEndpoints
{
    public static void MapParticipantsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/participants", (string? city, string? q) =>
        {

        });

        app.MapGet("/api/participants/{id}", (int id) =>
        {

        });

        app.MapPost("/api/participants", (CreatePartcipantRequest participant) =>
        {

        });

        app.MapPut("/api/participants/{id}", (UpdateParticipantRequest participant, int id) =>
        {

        });

        app.MapDelete("/api/paricipants/{id}", (int id) =>
        {

        });

        app.MapGet("/api/participants/{id}/prizes", (int id) =>
        {

        });
    }
}
