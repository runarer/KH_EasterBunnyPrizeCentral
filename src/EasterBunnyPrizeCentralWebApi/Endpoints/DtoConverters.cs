
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;
using EasterBunnyPrizeCentralWebApi.DTO.Service;

namespace EasterBunnyPrizeCentralWebApi.Endpoints;

internal static class DtoConverters
{
    public static ParticipantResponse FromServiceDtoToResponse(ParticipantDTO dto)
    {
        return new ParticipantResponse
        {
            Id = dto.Id,
            FullName = dto.FullName,
            Age = dto.Age,
            City = dto.City,
            CreatedAtUtc = dto.CreatedAtUtc,
            UpdatedAtUtc = dto.UpdatedAtUtc,
        };
    }
    public static PrizeResponse FromServiceDtoToResponse(PrizeDTO dto)
    {
        return new PrizeResponse
        {
            Id = dto.Id,
            Name = dto.Name,
            Value = dto.Value,
            Status = dto.Status,
            ParticipantId = dto.ParticipantId,
            CreatedAtUtc = dto.CreatedAtUtc,
            UpdatedAtUtc = dto.UpdatedAtUtc,
        };
    }
}
