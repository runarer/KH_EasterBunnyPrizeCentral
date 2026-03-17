
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;
using Microsoft.AspNetCore.Http.HttpResults;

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

        app.MapPost("/api/participants", async (IPrizeCentralService service, CreatePartcipantRequest participantRequest) =>
        {
            // This should already be validated
            var participantDTO = new AddParticipantDTO
            {
                FullName = participantRequest.FullName,
                Age = participantRequest.Age,
                City = participantRequest.City
            };
            var result = await service.AddParticipant(participantDTO);

            // This should not happen
            if (result is null)
                return Results.InternalServerError("Participant was not added");

            var participantResponse = new ParticipantResponse
            {
                Id = result.Id,
                FullName = result.FullName,
                Age = result.Age,
                City = result.City,
                CreatedAtUtc = result.CreatedAtUtc,
                UpdatedAtUtc = result.UpdatedAtUtc,
            };

            return Results.Created($"/api/participants/{result.Id}", participantResponse);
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
