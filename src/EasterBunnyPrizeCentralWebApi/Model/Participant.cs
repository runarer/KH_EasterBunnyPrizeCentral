
namespace EasterBunnyPrizeCentralCore.Model;

public class Participant
{
    public int Id { get; init; } // Er det trygt å bruke init?, forventer ikke Jason på besøk, så antageligvis

    public string FullName { get; set; } = null!;

    public int Age { get; set; }

    public string City { get; set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedArUtc { get; set; }

}
