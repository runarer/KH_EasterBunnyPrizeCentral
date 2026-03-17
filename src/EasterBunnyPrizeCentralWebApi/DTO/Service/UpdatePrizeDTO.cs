
namespace EasterBunnyPrizeCentralWebApi.DTO.Service;

public class UpdatePrizeDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Value { get; set; }
}
