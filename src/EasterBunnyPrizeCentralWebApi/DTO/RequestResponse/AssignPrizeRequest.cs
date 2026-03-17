
using System.ComponentModel.DataAnnotations;

namespace EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

public class AssignPrizeRequest
{
    [Required]
    public int Participant { get; set; }
}
