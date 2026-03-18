
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Model;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

public static class PrizesEndpoints
{
    public static void MapPrizesEndpoints(this WebApplication app)
    {
        app.MapGet("/api/prizes", async (IPrizeCentralService service, PrizeStatus? status, int? participantId, string? q) =>
        {
            var prizes = await service.GetPrizes(status, participantId, q);

            if (prizes.Type == ResultType.NotFound)
                return Results.NotFound($"Participant with id {participantId} was not found.");

            return Results.Ok(prizes.DTO!.Select(DtoConverters.FromServiceDtoToResponse).ToList());

        });

        app.MapGet("/api/prizes/{id}", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.GetPrize(id);

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Prize with id {id} was not found.");

            if (result.DTO is null)
                return Results.InternalServerError("Prize was empty");
            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));
        });

        app.MapPost("/api/prizes", async (IPrizeCentralService service, CreatePrizeRequest prize) =>
        {
            var newPrize = new AddPrizeDTO
            {
                Name = prize.Name,
                Value = prize.Value,
            };
            var result = await service.AddPrize(newPrize);

            if (result is null)
                return Results.InternalServerError("Prize was not added");
            return Results.Created($"/api/prize/{result.Id}", DtoConverters.FromServiceDtoToResponse(result));

        });

        app.MapPut("/api/prizes/{id}", async (IPrizeCentralService service, int id, UpdatePrizeRequest prize) =>
        {
            var updatePrize = new UpdatePrizeDTO
            {
                Id = prize.Id,
                Name = prize.Name,
                Value = prize.Value,
            };
            var result = await service.UpdatePrize(id, updatePrize);

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Id in body do not match id in URL");

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Prize with id {id} not found.");

            if (result.DTO is null)
                return Results.InternalServerError("Prize was empty");

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));

        });

        app.MapDelete("/api/prizes/{id}", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.DeletePrize(id);

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Prize with id {id} was not found.");

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Prize can be deleted since it's collected.");

            return Results.NoContent();

        });

        app.MapPost("/api/prizes/{id}/assign", async (IPrizeCentralService service, int id, AssignPrizeRequest assignPrizeRequest) =>
        {
            var result = await service.AssignPrize(id, assignPrizeRequest.Participant);

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Prize not in stock");

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Prize with id {id} not found.");

            if (result.DTO is null)
                return Results.InternalServerError("Prize was empty");

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));
        });

        app.MapPost("/api/prizes/{id}/collect", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.CollectPrize(id);

            if (result.Type == ResultType.Conflict)
                return Results.Conflict("Prize not assigned");

            if (result.Type == ResultType.NotFound)
                return Results.NotFound($"Prize with id {id} not found.");

            if (result.DTO is null)
                return Results.InternalServerError("Prize was empty");

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result.DTO));
        });

        app.MapGet("/api/prizes/statistics", async (IPrizeCentralService service) =>
        {
            var stats = await service.GetStatistics();

            return Results.Ok(new StatisticsResponse
            {
                TotalPrizes = stats.TotalPrizes,
                InStock = stats.InStock,
                Assigned = stats.Assigned,
                Collected = stats.Collected,
                TotalValue = stats.TotalValue,
                AverageValue = stats.AverageValue,
            });
        });
    }

}
