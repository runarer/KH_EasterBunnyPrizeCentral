
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EasterBunnyPrizeCentralWebApi.Repository;

public class DatabaseRepository : IPrizeCentralRepository
{
    private readonly PrizeCentralDbContext _dbContext;

    public DatabaseRepository(PrizeCentralDbContext dbContext)
    {
        _dbContext = dbContext;
        dbContext.Database.Migrate();
    }

    public async Task<Participant> AddParticipant(Participant participant)
    {
        await _dbContext.Participants.AddAsync(participant);
        await _dbContext.SaveChangesAsync();

        return participant;
    }

    public async Task<Prize> AddPrize(Prize prize)
    {
        await _dbContext.Prizes.AddAsync(prize);
        await _dbContext.SaveChangesAsync();

        return prize;
    }

    public async Task DeleteParticipant(int id)
    {
        await _dbContext.Participants.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task DeletePrize(int id)
    {
        await _dbContext.Prizes.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<Participant?> GetParticipant(int id)
    {
        return await _dbContext.Participants.FindAsync(id);
    }

    public async Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null)
    {
        IQueryable<Participant> query = _dbContext.Participants;

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(participant => participant.City.Equals(city, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(participant => participant.FullName.Contains(q, StringComparison.OrdinalIgnoreCase));

        return await query.ToListAsync();
    }
    public async Task<Prize?> GetPrize(int id)
    {
        return await _dbContext.Prizes.FindAsync(id);
    }

    public async Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null)
    {
        IQueryable<Prize> query = _dbContext.Prizes;

        if (status is not null)
            query = query.Where(item => item.Status == status.Value);

        if (participantId is not null)
            query = query.Where(item => item.ParticipantId == participantId.Value);

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(item => item.Name.Contains(q));

        return await query.ToListAsync();
    }

    public async Task Save()
    {
        await _dbContext.SaveChangesAsync();
    }
}
