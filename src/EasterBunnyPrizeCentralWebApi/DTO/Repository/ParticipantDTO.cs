
namespace EasterBunnyPrizeCentralWebApi.DTO.Repository;

public class ParticipantDTO
{
    public int Id { get; init; }

    public string FullName { get; set; } = null!;

    public int Age { get; set; }

    public string City { get; set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
