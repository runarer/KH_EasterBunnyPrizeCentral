
using System.ComponentModel.DataAnnotations;

namespace EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

public class UpdatePrizeRequest
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name need to be between 2 and 80 characters long.")]
    public string Name { get; set; } = null!;
    [Required]
    [Range(0, 10000, ErrorMessage = "Prize value cant be more than 10000")]
    public decimal Value { get; set; }
}
