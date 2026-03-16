

using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Service;

public class PrizeCentralService : IPrizeCentralService
{
    public Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant)
    {
        throw new NotImplementedException();
    }

    public Task<PrizeDTO> AddPrize(AddPrizeDTO prize)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PrizeDTO>> AssignPrize(int prizeId, int participantId)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PrizeDTO>> CollectPrize(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ParticipantDTO>> DeleteParticipant(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PrizeDTO>> DeletePrize(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ParticipantDTO>> GetParticipant(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PrizeDTO>> GetPrize(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, string? q = null)
    {
        throw new NotImplementedException();
    }

    public Task<Result<ParticipantDTO>> UpdateParticipant(int id, AddParticipantDTO participant)
    {
        throw new NotImplementedException();
    }

    public Task<Result<PrizeDTO>> UpdatePrize(int id, AddPrizeDTO prize)
    {
        throw new NotImplementedException();
    }
}
