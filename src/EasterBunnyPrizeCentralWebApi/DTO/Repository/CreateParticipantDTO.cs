
namespace EasterBunnyPrizeCentralWebApi.DTO.Repository;

public class CreateParticipantDTO
{
    public required string FullName { get; set; }

    public int Age { get; set; }

    public required string City { get; set; }
}
