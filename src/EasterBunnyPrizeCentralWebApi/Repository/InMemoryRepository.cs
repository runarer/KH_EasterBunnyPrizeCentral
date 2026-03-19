
using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Repository;

public class InMemoryRepository : IPrizeCentralRepository
{
    private readonly List<Prize> _prizes = [];
    private readonly List<Participant> _participants = [];
    public async Task<Participant> AddParticipant(Participant participant)
    {
        participant.Id = _participants.Count;

        _participants.Add(participant);

        return participant;
    }

    public async Task<Prize> AddPrize(Prize prize)
    {
        prize.Id = _prizes.Count;

        _prizes.Add(prize);

        return prize;
    }

    public async Task DeleteParticipant(int id)
    {
        _participants.RemoveAt(id);
    }

    public async Task DeletePrize(int id)
    {
        _prizes.RemoveAt(id);
    }

    public async Task<Participant?> GetParticipant(int id)
    {
        if (id < 0 || id >= _participants.Count)
            return null;
        return _participants[id];
    }

    public async Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null)
    {
        var query = _participants.AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(prize => prize.City == city);

        if (q is not null)
            query = query.Where(prize => prize.FullName.Contains(q));

        return [.. query];
    }

    public async Task<Prize?> GetPrize(int id)
    {
        if (id < 0 || id >= _participants.Count)
            return null;
        return _prizes[id];
    }

    public async Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null)
    {
        var query = _prizes.AsQueryable();

        if (status is not null)
            query = query.Where(prize => prize.Status == status);

        if (participantId is not null)
            query = query.Where(prize => prize.ParticipantId == participantId);

        if (q is not null)
            query = query.Where(prize => prize.Name.Contains(q));

        return [.. query];
    }

    // public async Task<Participant?> UpdateParticipant(int id, Participant participant)
    // {
    //     if (id < 0 || id >= _participants.Count)
    //         return null;

    //     _participants[id] = participant;

    //     return _participants[id];
    // }

    // public async Task<Prize?> UpdatePrize(int id, Prize prize)
    // {
    //     if (id < 0 || id >= _participants.Count)
    //         return null;

    //     _prizes[id] = prize;

    //     return _prizes[id];
    // }
    public async Task Save() { }
}
