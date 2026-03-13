
using System.ComponentModel.DataAnnotations;

namespace EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

public class UpdateParticipantRequest
{
    public int Id { get; set; }
    [Required]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name need to be between 2 and 80 characters long.")]
    public string FullName { get; set; } = null!;

    [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
    public int Age { get; set; }
    [Required]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "City needs to be between 2 and 80 characters long.")]
    public string City { get; set; } = null!;

}
