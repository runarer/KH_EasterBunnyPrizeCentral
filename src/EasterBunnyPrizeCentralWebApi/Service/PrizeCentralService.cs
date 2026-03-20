

using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Exceptions;

namespace EasterBunnyPrizeCentralWebApi.Service;

public class PrizeCentralService(IPrizeCentralRepository repository) : IPrizeCentralService
{

    private readonly IPrizeCentralRepository _repository = repository;
    public async Task<ParticipantDTO> AddParticipant(AddParticipantDTO participant)
    {
        var creationTime = DateTime.UtcNow;
        var newParticipant = new Participant
        {
            FullName = participant.FullName,
            Age = participant.Age,
            City = participant.City,
            CreatedAtUtc = creationTime,
            UpdatedAtUtc = creationTime
        };

        var addedParticipant = await _repository.AddParticipant(newParticipant);

        return FromModelToDTO(addedParticipant);
    }

    public async Task<PrizeDTO> AddPrize(AddPrizeDTO prize)
    {
        var creationTime = DateTime.UtcNow;
        var newPrize = new Prize
        {
            Name = prize.Name,
            Value = prize.Value,
            Status = PrizeStatus.InStock,
            CreatedAtUtc = creationTime,
            UpdatedAtUtc = creationTime
        };

        var addedPrize = await _repository.AddPrize(newPrize);

        return FromModelToDTO(addedPrize);
    }

    public async Task<PrizeDTO> AssignPrize(int prizeId, int participantId)
    {
        var prize = await _repository.GetPrize(prizeId)
            ?? throw new PrizeNotFoundException(prizeId);

        var participant = await _repository.GetParticipant(participantId)
            ?? throw new ParticipantNotFoundException(participantId);

        if (prize.Status != PrizeStatus.InStock)
            throw new ConflictException("Prize not in stock.");

        prize.Status = PrizeStatus.Assigned;
        prize.ParticipantId = participant.Id;
        prize.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.Save();

        return FromModelToDTO(prize);

    }

    public async Task<PrizeDTO> CollectPrize(int id)
    {
        var prize = await _repository.GetPrize(id) ?? throw new PrizeNotFoundException(id);

        if (prize.Status != PrizeStatus.Assigned)
            throw new ConflictException("Prize is not assigned so it can't be collected.");

        prize.Status = PrizeStatus.Collected;
        prize.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.Save();

        return FromModelToDTO(prize);
    }

    public async Task DeleteParticipant(int id)
    {
        _ = await _repository.GetParticipant(id) ?? throw new ParticipantNotFoundException(id);

        var prizes = await _repository.GetPrizes(null, id, null);
        if (prizes.Count > 0)
            throw new ConflictException("Participants got some prizes and can't be deleted.");

        await _repository.DeleteParticipant(id);
    }

    public async Task DeletePrize(int id)
    {
        var prize = await _repository.GetPrize(id) ?? throw new PrizeNotFoundException(id);

        if (prize.Status == PrizeStatus.Collected)
            throw new ConflictException($"Prize with id {id} got status {prize.Status} and can't be deleted");

        await _repository.DeletePrize(id);
    }

    public async Task<ParticipantDTO> GetParticipant(int id)
    {
        var participant = await _repository.GetParticipant(id) ?? throw new ParticipantNotFoundException(id);

        return FromModelToDTO(participant);
    }

    public async Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null)
    {
        var participants = await _repository.GetParticipants(city, q);
        return [.. participants.Select(FromModelToDTO)];
    }

    public async Task<PrizeDTO> GetPrize(int id)
    {
        var prize = await _repository.GetPrize(id) ?? throw new PrizeNotFoundException(id);

        return FromModelToDTO(prize);
    }

    public async Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null)
    {
        if (participantId is not null)
            _ = await _repository.GetParticipant(participantId.Value) ?? throw new ParticipantNotFoundException(participantId.Value);


        var prizes = await _repository.GetPrizes(status, participantId, q);
        return [.. prizes.Select(FromModelToDTO)];
    }

    public async Task<ParticipantDTO> UpdateParticipant(int id, UpdateParticipantDTO update)
    {
        if (id != update.Id)
            throw new ConflictException($"Id {id} in query did not match id {update.Id} in body.");

        var participant = await _repository.GetParticipant(id) ?? throw new ParticipantNotFoundException(id);

        // Should I check individual if they are different before reassigning?
        // Will this save instructions on the serverside?
        if (participant.FullName != update.FullName || participant.Age != update.Age || participant.City != update.City)
        {
            participant.FullName = update.FullName;
            participant.Age = update.Age;
            participant.City = update.City;
            participant.UpdatedAtUtc = DateTime.UtcNow;
            await _repository.Save();
        }

        return FromModelToDTO(participant);
    }

    public async Task<PrizeDTO> UpdatePrize(int id, UpdatePrizeDTO update)
    {
        if (id != update.Id)
            throw new ConflictException($"Id {id} in query did not match id {update.Id} in body.");

        var prize = await _repository.GetPrize(id) ?? throw new PrizeNotFoundException(id);

        if (prize.Name != update.Name || prize.Value != update.Value)
        {
            prize.Name = update.Name;
            prize.Value = update.Value;
            prize.UpdatedAtUtc = DateTime.UtcNow;
            await _repository.Save();
        }

        return FromModelToDTO(prize);
    }

    public async Task<StatisticsDTO> GetStatistics()
    {
        var prizes = await _repository.GetPrizes();

        if (prizes.Count < 1)
            return new StatisticsDTO { };

        return prizes.Aggregate(new
        {
            InStock = 0,
            Assigned = 0,
            Collected = 0,
            TotalValue = 0M
        },
        (stat, prize) => new
        {
            InStock = stat.InStock + (prize.Status == PrizeStatus.InStock ? 1 : 0),
            Assigned = stat.Assigned + (prize.Status == PrizeStatus.Assigned ? 1 : 0),
            Collected = stat.Collected + (prize.Status == PrizeStatus.Collected ? 1 : 0),
            TotalValue = stat.TotalValue + prize.Value,
        },
        (stats) => new StatisticsDTO
        {
            TotalPrizes = stats.InStock + stats.Assigned + stats.Collected,
            InStock = stats.InStock,
            Assigned = stats.Assigned,
            Collected = stats.Collected,
            TotalValue = stats.TotalValue,
            AverageValue = stats.TotalValue / (stats.InStock + stats.Assigned + stats.Collected),
        });
    }

    private ParticipantDTO FromModelToDTO(Participant participant)
    {
        return new ParticipantDTO
        {
            Id = participant.Id,
            FullName = participant.FullName,
            Age = participant.Age,
            City = participant.City,
            CreatedAtUtc = participant.CreatedAtUtc,
            UpdatedAtUtc = participant.UpdatedAtUtc,
        };
    }
    private PrizeDTO FromModelToDTO(Prize prize)
    {
        return new PrizeDTO
        {
            Id = prize.Id,
            Name = prize.Name,
            Value = prize.Value,
            Status = prize.Status,
            ParticipantId = prize.ParticipantId,
            CreatedAtUtc = prize.CreatedAtUtc,
            UpdatedAtUtc = prize.UpdatedAtUtc,
        };
    }
}
