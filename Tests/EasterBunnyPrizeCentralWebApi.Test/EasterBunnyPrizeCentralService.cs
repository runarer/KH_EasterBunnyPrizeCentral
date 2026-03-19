
using EasterBunnyPrizeCentralWebApi.Model;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Service;
using EasterBunnyPrizeCentralWebApi.Exceptions;

namespace EasterBunnyPrizeCentralWebApi.Test;

public class EasterBunnyPrizeCentralService
{
    [Fact]
    public async Task AssignPrize_AssignPrizeThatsInStock_ReturnThePrizeWithUpdatedStatus()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);

        // Assign prize
        var result = await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Assure returned prize and Ok
        Assert.NotNull(result);
        Assert.Equal(PrizeStatus.Assigned, result.Status);
        Assert.Equal(prize.Name, result.Name);
        Assert.Equal(prize.Value, result.Value);
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsAlreadyAssigned_ThrowConflict()
    {
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Assign prize second time
        // var result = await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Assure throws ConflictException
        await Assert.ThrowsAsync<ConflictException>(async () => await service.AssignPrize(addedPrize.Id, addedParticipant.Id));
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsCollected_ThrowsConflict()
    {
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);
        await service.CollectPrize(addedPrize.Id);

        // Assign prize
        // var result = await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Assure return Conflict
        await Assert.ThrowsAsync<ConflictException>(async () => await service.AssignPrize(addedPrize.Id, addedParticipant.Id));
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsAssigned_ReturnPrizeWithCollectedAsStatus()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Collect prize
        var result = await service.CollectPrize(addedPrize.Id);

        // Assure returned prize and Ok
        Assert.NotNull(result);
        Assert.Equal(PrizeStatus.Collected, result.Status);
        Assert.Equal(prize.Name, result.Name);
        Assert.Equal(prize.Value, result.Value);
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsInStock_ThrowsConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        var addedPrize = await repository.AddPrize(prize);

        // Collect prize, not assigned
        await Assert.ThrowsAsync<ConflictException>(async () => await service.CollectPrize(addedPrize.Id));

    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsCollected_ThrowsConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);
        await service.CollectPrize(addedPrize.Id);

        // Collect prize, already collected, throw
        await Assert.ThrowsAsync<ConflictException>(async () => await service.CollectPrize(addedPrize.Id));
    }

    [Fact]
    public async Task DeletePrize_DeleteAPrizeThatsCollected_ThrowsConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);
        await service.CollectPrize(addedPrize.Id);

        // Collect prize, already collected
        await Assert.ThrowsAsync<ConflictException>(async () => await service.DeletePrize(addedPrize.Id));

    }

    [Fact]
    public async Task DeleteParticipant_DeleteParticipantWithAnAssignedPrize_ThrowsConflict()
    {
        // Add prize
        IPrizeCentralRepository repository = new InMemoryRepository();
        IPrizeCentralService service = new PrizeCentralService(repository);
        var prize = new Prize { Name = "Test Prize Item", Value = 12.99M, };
        var addedPrize = await repository.AddPrize(prize);
        var participant = new Participant { FullName = "Test Participant", Age = 12, City = "Test City" };
        var addedParticipant = await repository.AddParticipant(participant);
        await service.AssignPrize(addedPrize.Id, addedParticipant.Id);

        // Collect prize, already collected
        await Assert.ThrowsAsync<ConflictException>(async () => await service.DeleteParticipant(addedPrize.Id));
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
            return _participants[id];
        }

        public async Task<IReadOnlyList<Participant>> GetParticipants(string? city = null, string? q = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Prize?> GetPrize(int id)
        {
            return _prizes[id];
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
        public async Task Save() { }

        public async Task<IReadOnlyList<Prize>> GetParticipantPrizes(int id)
        {
            return [.. _prizes.Where(prize => prize.ParticipantId == id)];
        }

        public async Task<IReadOnlyList<Prize>> GetPrizes(PrizeStatus? status = null, int? participantId = null, string? q = null)
        {
            var query = _prizes.AsQueryable();

            if (status is not null)
                query = query.Where(prize => prize.Status == status);

            if (q is not null)
                query = query.Where(prize => prize.Name.Contains(q));

            return [.. query];
        }
    }
}
