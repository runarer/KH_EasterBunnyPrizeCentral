

namespace EasterBunnyPrizeCentralWebApi.Model;

public class Prize
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Value { get; set; }

    public PrizeStatus Status { get; set; }

    public int? ParticipantId { get; set; } // Er det ikke bedre med Participant? her isteden for int?, efcore skal håndtere dette.

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}

public enum PrizeStatus { InStock, Assigned, Collected }
