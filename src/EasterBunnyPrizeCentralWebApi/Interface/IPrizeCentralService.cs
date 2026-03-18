
using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;

namespace EasterBunnyPrizeCentralWebApi.Interface;

public interface IPrizeCentralService
{
    Task<PrizeDTO> AddPrize(AddPrizeDTO prize);
    Task<Result<IReadOnlyList<PrizeDTO>>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null);
    Task<Result<PrizeDTO>> GetPrize(int id);
    Task<Result<PrizeDTO>> UpdatePrize(int id, UpdatePrizeDTO prize);
    Task<Result<PrizeDTO>> AssignPrize(int prizeId, int participantId);
    Task<Result<PrizeDTO>> CollectPrize(int id);
    Task<Result<PrizeDTO>> DeletePrize(int id);
    Task<StatisticsDTO> GetStatistics();

    Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant);
    Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null);
    Task<Result<ParticipantDTO>> GetParticipant(int id);
    Task<Result<ParticipantDTO>> UpdateParticipant(int id, UpdateParticipantDTO participant);
    Task<Result<ParticipantDTO>> DeleteParticipant(int id);
}

public record Result<T>(ResultType Type, T? DTO);
public enum ResultType { Ok, NotFound, Conflict }
