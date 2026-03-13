
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Repository;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralRepository
{
    Task<PrizeDTO> AddPrize(CreatePrizeDTO prize);
    Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, string? q = null);
    Task<PrizeDTO?> GetPrize(int id);
    Task<PrizeDTO?> UpdatePrize(int id, CreatePrizeDTO prize);
    Task<PrizeDTO> AssignPrize(int prizeId, int participantId);
    Task<PrizeDTO> CollectPrize(int id);
    Task DeletePrize(int id);

    Task<ParticipantDTO> AddParticipant(CreateParticipantDTO participant);
    Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null);
    Task<ParticipantDTO?> GetParticipant(int id);
    Task<ParticipantDTO?> UpdateParticipant(int id, CreateParticipantDTO participant);
    Task DeleteParticipant(int id);
}
