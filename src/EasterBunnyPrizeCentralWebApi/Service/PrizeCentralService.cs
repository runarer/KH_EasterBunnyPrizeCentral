

using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.DTO.Service;
using EasterBunnyPrizeCentralWebApi.Interface;

namespace EasterBunnyPrizeCentralWebApi.Service;

public class PrizeCentralService(IPrizeCentralRepository repository) : IPrizeCentralService
{

    IPrizeCentralRepository _repository = repository;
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
        var prize = await _repository.GetPrize(prizeId);
        // if (prize is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        var participant = await _repository.GetParticipant(participantId);
        // if (participant is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        // if (prize.Status != PrizeStatus.InStock)
        //     return new PrizeDTO(ResultType.Conflict, null);

        prize.Status = PrizeStatus.Assigned;
        prize.ParticipantId = participant.Id;
        prize.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.Save();

        return FromModelToDTO(prize);

    }

    public async Task<PrizeDTO> CollectPrize(int id)
    {
        var prize = await _repository.GetPrize(id);
        // if (prize is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        // if (prize.Status != PrizeStatus.Assigned)
        //     return new PrizeDTO(ResultType.Conflict, null);

        prize.Status = PrizeStatus.Collected;
        prize.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.Save();

        return FromModelToDTO(prize);
    }

    public async Task DeleteParticipant(int id)
    {
        var participant = await _repository.GetParticipant(id);
        // if (participant is null)
        //     return new ParticipantDTO(ResultType.NotFound, null);

        var prizes = await _repository.GetPrizes(null, id, null);
        // if (prizes.Count > 0)
        //     return new ParticipantDTO(ResultType.Conflict, null);

        await _repository.DeleteParticipant(id);
    }

    public async Task DeletePrize(int id)
    {
        var prize = await _repository.GetPrize(id);
        // if (prize is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        // if (prize.Status == PrizeStatus.Collected)
        //     return new PrizeDTO(ResultType.Conflict, null);

        await _repository.DeletePrize(id);
    }

    public async Task<ParticipantDTO> GetParticipant(int id)
    {
        var participant = await _repository.GetParticipant(id);
        // if (participant is null)
        //     return new ParticipantDTO(ResultType.NotFound, null);

        return FromModelToDTO(participant);
    }

    public async Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null)
    {
        var participants = await _repository.GetParticipants(city, q);
        return [.. participants.Select(FromModelToDTO)];
    }

    public async Task<PrizeDTO> GetPrize(int id)
    {
        var prize = await _repository.GetPrize(id);
        // if (prize is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        return FromModelToDTO(prize);
    }

    public async Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null)
    {
        if (participantId is not null)
        {
            var participant = await _repository.GetParticipant(participantId.Value);
            // if (participant is null)
            //     return new Result<IReadOnlyList<PrizeDTO>>(ResultType.NotFound, []);
        }

        var prizes = await _repository.GetPrizes(status, participantId, q);
        return [.. prizes.Select(FromModelToDTO)];
    }

    public async Task<ParticipantDTO> UpdateParticipant(int id, UpdateParticipantDTO update)
    {
        // if (id != update.Id)
        //     return new ParticipantDTO(ResultType.Conflict, null);

        var participant = await _repository.GetParticipant(id);
        // if (participant is null)
        //     return new ParticipantDTO(ResultType.NotFound, null);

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
        // if (id != update.Id)
        //     return new PrizeDTO(ResultType.Conflict, null);

        var prize = await _repository.GetPrize(id);
        // if (prize is null)
        //     return new PrizeDTO(ResultType.NotFound, null);

        // Should I check individual if they are different before reassigning?
        // Will this save instructions on the serverside?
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
