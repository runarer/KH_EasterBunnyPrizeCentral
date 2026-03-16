
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Service;

namespace EasterBunnyPrizeCentralWebApi.Test;

public class EasterBunnyPrizeCentralService
{
    [Fact]
    public async Task AssignPrize_AssignPrizeThatsInStock_ReturnOkAndThePrizeWithUpdatedStatus()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);

        // Assign prize
        var result = await service.AssignPrize(addedPrize.Id, 0);

        // Assure returned prize and Ok
        Assert.Equal(ResultType.Ok, result.Type);
        Assert.NotNull(result.DTO);
        Assert.Equal(prize.Name, result.DTO.Name);
        Assert.Equal(prize.Value, result.DTO.Value);
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsAlreadyAssigned_ReturnConflict()
    {
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        await service.AssignPrize(addedPrize.Id, 0);

        // Assign prize second time
        var result = await service.AssignPrize(addedPrize.Id, 0);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsCollected_ReturnConflict()
    {
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);

        // Assign prize
        var result = await service.AssignPrize(addedPrize.Id, 0);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsAssigned_ReturnOk()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        await service.AssignPrize(addedPrize.Id, 0);

        // Collect prize
        var result = await service.CollectPrize(addedPrize.Id);

        // Assure returned prize and Ok
        Assert.Equal(ResultType.Ok, result.Type);
        Assert.NotNull(result.DTO);
        Assert.Equal(prize.Name, result.DTO.Name);
        Assert.Equal(prize.Value, result.DTO.Value);
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsInStock_ReturnConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);

        // Collect prize, not assigned
        var result = await service.CollectPrize(addedPrize.Id);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsCollected_ReturnConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        await service.AssignPrize(addedPrize.Id, 0);
        await service.CollectPrize(addedPrize.Id);

        // Collect prize, already collected
        var result = await service.CollectPrize(addedPrize.Id);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    [Fact]
    public async Task DeletePrize_DeleteAPrizeThatsCollected_ReturnConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        await service.AssignPrize(addedPrize.Id, 0);
        await service.CollectPrize(addedPrize.Id);

        // Collect prize, already collected
        var result = await service.DeletePrize(addedPrize.Id);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    [Fact]
    public async Task DeleteParticipant_DeleteParticipantWithAnAssignedPrize_ReturnConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService();
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        await service.AssignPrize(addedPrize.Id, 0);

        // Collect prize, already collected
        var result = await service.DeletePrize(addedPrize.Id);

        // Assure return Conflict
        Assert.Equal(ResultType.Conflict, result.Type);
        Assert.Null(result.DTO);
    }

    private class InMemoryRepository : IPrizeCentralRepository
    {
        private List<Prize> _prizes = [];
        private List<Participant> _participants = [];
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

        public async Task<Prize> AssignPrize(int prizeId, int participantId)
        {
            _prizes[prizeId].Status = PrizeStatus.Assigned;
            _prizes[prizeId].ParticipantId = participantId;
            return _prizes[prizeId];
        }

        public async Task<Prize> CollectPrize(int id)
        {
            _prizes[id].Status = PrizeStatus.Collected;
            return _prizes[id];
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
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Prize?> GetPrize(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, string? q = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Participant?> UpdateParticipant(int id, Participant participant)
        {
            throw new NotImplementedException();
        }

        public async Task<Prize?> UpdatePrize(int id, Prize prize)
        {
            throw new NotImplementedException();
        }
    }
}
