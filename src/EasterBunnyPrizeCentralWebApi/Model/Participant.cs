
namespace EasterBunnyPrizeCentralWebApi.Model;

public class Participant
{
    public int Id { get; set; }

    public required string FullName { get; set; } = null!;

    public required int Age { get; set; }

    public required string City { get; set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

}
