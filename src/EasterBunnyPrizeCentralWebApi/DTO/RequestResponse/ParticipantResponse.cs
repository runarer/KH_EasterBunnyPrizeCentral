
using System.ComponentModel.DataAnnotations;

namespace EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

public class ParticipantResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public int Age { get; set; }
    public string City { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
