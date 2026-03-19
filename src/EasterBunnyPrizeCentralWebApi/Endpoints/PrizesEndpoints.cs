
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

            return Results.Ok(prizes.Select(DtoConverters.FromServiceDtoToResponse).ToList());

        });

        app.MapGet("/api/prizes/{id}", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.GetPrize(id);


            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result));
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

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result));

        });

        app.MapDelete("/api/prizes/{id}", async (IPrizeCentralService service, int id) =>
        {
            await service.DeletePrize(id);

            return Results.NoContent();

        });

        app.MapPost("/api/prizes/{id}/assign", async (IPrizeCentralService service, int id, AssignPrizeRequest assignPrizeRequest) =>
        {
            var result = await service.AssignPrize(id, assignPrizeRequest.Participant);


            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result));
        });

        app.MapPost("/api/prizes/{id}/collect", async (IPrizeCentralService service, int id) =>
        {
            var result = await service.CollectPrize(id);

            return Results.Ok(DtoConverters.FromServiceDtoToResponse(result));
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
