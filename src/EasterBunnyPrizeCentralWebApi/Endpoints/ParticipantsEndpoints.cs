
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class ParticipantsEndpoints
{
    public static void MapParticipantsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/participants", async (IPrizeCentralService service, string? city, string? q) =>
        {
            var participants = await service.GetParticipants(city, q);

            return Results.Ok(participants.Select(DtoConverters.FromServiceDtoToResponse).ToList());
        });

        app.MapGet("/api/participants/{id}", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.GetParticipant(id);

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Participant with id {id} not found.");

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Unknown conflict occured!");

            if (result.DTO is null)
                return Results.InternalServerError("Participant was empty");

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));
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

            var participantResponse = DtoConverters.FromServiceDtoToResponse(result);

            return Results.Created($"/api/participants/{result.Id}", participantResponse);
        });

        app.MapPut("/api/participants/{id}", async (IPrizeCentralService service, UpdateParticipantRequest participant, int id) =>
        {

            var participantDto = new UpdateParticipantDTO
            {
                Id = participant.Id,
                FullName = participant.FullName,
                Age = participant.Age,
                City = participant.City,
            };

            var result = await service.UpdateParticipant(id, participantDto);

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Id in body do not match id in URL");

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Participant with id {id} not found.");

            if (result.DTO is null)
                return Results.InternalServerError("Participant was empty");

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));

        });

        app.MapDelete("/api/participants/{id}", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.DeleteParticipant(id);

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Participant with id {id} not found.");

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Participant could not be deleted.");

            return Results.NoContent();

        });

        app.MapGet("/api/participants/{id}/prizes", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.GetPrizes(null, id, null);

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Participant with id {id} not found.");

            return Results.Ok(result.DTO!.Select(prize => DtoConverters.FromServiceDtoToResponse(prize)).ToList());
        });
    }
}
