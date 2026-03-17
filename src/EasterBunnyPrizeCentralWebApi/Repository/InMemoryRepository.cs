
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Repository;

public class InMemoryRepository : IPrizeCentralRepository
{
    public Task<Participant> AddParticipant(Participant participant)
    {
        throw new NotImplementedException();
    }

    public Task<Prize> AddPrize(Prize prize)
    {
        throw new NotImplementedException();
    }

    public Task DeleteParticipant(int id)
    {
        throw new NotImplementedException();
    }

    public Task DeletePrize(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Participant?> GetParticipant(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Prize>> GetParticipantPrizes(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null)
    {
        throw new NotImplementedException();
    }

    public Task<Prize?> GetPrize(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, string? q = null)
    {
        throw new NotImplementedException();
    }

    public Task Save()
    {
        throw new NotImplementedException();
    }

    public Task<Participant?> UpdateParticipant(int id, Participant participant)
    {
        throw new NotImplementedException();
    }

    public Task<Prize?> UpdatePrize(int id, Prize prize)
    {
        throw new NotImplementedException();
    }
}
