
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Repository;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralRepository
{
    Task<PrizeDTO> AddPrize(AddPrizeDTO prize);
    Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, string? q = null);
    Task<PrizeDTO?> GetPrize(int id);
    Task<PrizeDTO?> UpdatePrize(int id, AddPrizeDTO prize);
    Task DeletePrize(int id);


    Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant);
    Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null);
    Task<ParticipantDTO?> GetParticipant(int id);
    Task<ParticipantDTO?> UpdateParticipant(int id, AddParticipantDTO participant);
    Task DeleteParticipant(int id);

}
