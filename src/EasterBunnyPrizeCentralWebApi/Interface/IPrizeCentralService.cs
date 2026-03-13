
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralService
{
    Task<PrizeDTO> AddPrize(AddParticipantDTO prize);
    Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, string? q = null);
    Task<Result<PrizeDTO>> GetPrize(int id);
    Task<Result<PrizeDTO>> UpdatePrize(int id, AddPrizeDTO prize);
    Task<Result<PrizeDTO>> AssignPrize(int prizeId, int participantId);
    Task<Result<PrizeDTO>> CollectPrize(int id);
    Task DeletePrize(int id);

    Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant);
    Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null);
    Task<Result<ParticipantDTO>> GetParticipant(int id);
    Task<Result<ParticipantDTO>> UpdateParticipant(int id, AddParticipantDTO participant);
    Task DeleteParticipant(int id);

}

public record Result<T>(Type Type, T? FoundItemDTO);
public enum Type { Ok, NotFound, Conflict }
