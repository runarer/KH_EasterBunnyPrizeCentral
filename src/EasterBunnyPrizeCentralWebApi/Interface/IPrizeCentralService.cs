
using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralService
{
    Task<PrizeDTO> AddPrize(AddPrizeDTO prize);
    Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null);
    Task<PrizeDTO> GetPrize(int id);
    Task<PrizeDTO> UpdatePrize(int id, UpdatePrizeDTO prize);
    Task<PrizeDTO> AssignPrize(int prizeId, int participantId);
    Task<PrizeDTO> CollectPrize(int id);
    Task DeletePrize(int id);
    Task<StatisticsDTO> GetStatistics();

    Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant);
    Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null);
    Task<ParticipantDTO> GetParticipant(int id);
    Task<ParticipantDTO> UpdateParticipant(int id, UpdateParticipantDTO participant);
    Task DeleteParticipant(int id);
}
