
using EasterBunnyPrizeCentralWebApi.Model;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralRepository
{
    Task<Prize> AddPrize(Prize prize);
    Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null);
    Task<Prize?> GetPrize(int id);
    // Task<Prize?> UpdatePrize(int id, Prize prize);
    Task DeletePrize(int id);

    Task<Participant> AddParticipant(Participant participant);
    Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null);
    Task<Participant?> GetParticipant(int id);
    // Task<Participant?> UpdateParticipant(int id, Participant participant);
    Task DeleteParticipant(int id);

    Task Save();
}
