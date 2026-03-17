
using EasterBunnyPrizeCentralWebApi.Model;

namespace EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

public class PrizeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Value { get; set; }
    public PrizeStatus Status { get; set; }
    public int? ParticipantId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
