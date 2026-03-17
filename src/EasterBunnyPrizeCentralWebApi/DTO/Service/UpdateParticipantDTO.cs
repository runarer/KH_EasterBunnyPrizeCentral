using System;

namespace EasterBunnyPrizeCentralWebApi.DTO.Service;

public class UpdateParticipantDTO
{
    public int Id { get; set; }
    public required string FullName { get; set; }

    public int Age { get; set; }

    public required string City { get; set; }
}
