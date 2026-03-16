
using EasterBunnyPrizeCentralCore.Model;
using EasterBunnyPrizeCentralWebApi.Interface;
using EasterBunnyPrizeCentralWebApi.Repository;
using EasterBunnyPrizeCentralWebApi.DTO.Repository;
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
        var prize = new CreatePrizeDTO { Name = "Test Prize Item", Value = 12.99M, };
        var participant = new CreateParticipantDTO { FullName = "Test Participant", Age = 12, City = "Test City" };
        repository.AddPrize(prize);
        repository.AddParticipant(participant);

        // Assign prize

        // Assure returned prize and Ok
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsAlreadyAssigned_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task AssignPrize_AssignPrizeThatsCollected_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsAssigned_ReturnOk()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsInStock_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task CollectPrize_CollectPrizeThatsCollected_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task DeletePrize_DeleteAPrizeThatsCollected_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    [Fact]
    public async Task DeleteParticipant_DeleteParticipantWithAnAssignedPrize_ReturnConflict()
    {
        throw new NotImplementedException("Method not implemented yet");
    }

    private class InMemoryRepository : IPrizeCentralRepository
    {
        private List<Prize> _prizes = [];
        private List<Participant> _participants = [];
        public async Task<ParticipantDTO> AddParticipant(CreateParticipantDTO participant)
        {
            var id = _participants.Count;
            var newParticipant = FromDTOToModel(participant, id);

            _participants.Add(newParticipant);

            return FromModelToDTO(newParticipant);
        }

        public async Task<PrizeDTO> AddPrize(CreatePrizeDTO prize)
        {
            var id = _prizes.Count;
            var newPrize = FromDTOToModel(prize, id);

            _prizes.Add(newPrize);

            return FromModelToDTO(newPrize);
        }

        public async Task<PrizeDTO> AssignPrize(int prizeId, int participantId)
        {
            _prizes[prizeId].Status = PrizeStatus.Assigned;
            _prizes[prizeId].ParticipantId = participantId;
            return FromModelToDTO(_prizes[prizeId]);
        }

        public async Task<PrizeDTO> CollectPrize(int id)
        {
            _prizes[id].Status = PrizeStatus.Collected;
            return FromModelToDTO(_prizes[id]);
        }

        public async Task DeleteParticipant(int id)
        {
            _participants.RemoveAt(id);
        }

        public async Task DeletePrize(int id)
        {
            _prizes.RemoveAt(id);
        }

        public async Task<ParticipantDTO?> GetParticipant(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<ParticipantDTO>> GetParticipants(string? city = null, string? q = null)
        {
            throw new NotImplementedException();
        }

        public async Task<PrizeDTO?> GetPrize(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<PrizeDTO>> GetPrizes(PrizeStatus? status = null, string? q = null)
        {
            throw new NotImplementedException();
        }

        public async Task<ParticipantDTO?> UpdateParticipant(int id, CreateParticipantDTO participant)
        {
            throw new NotImplementedException();
        }

        public async Task<PrizeDTO?> UpdatePrize(int id, CreatePrizeDTO prize)
        {
            throw new NotImplementedException();
        }

        private static Participant FromDTOToModel(CreateParticipantDTO participant, int id)
        {
            return new Participant
            {
                Id = id,
                FullName = participant.FullName,
                Age = participant.Age,
                City = participant.City,
                CreatedAtUtc = DateTime.Now,
                UpdatedAtUtc = DateTime.Now
            };
        }
        private static ParticipantDTO FromModelToDTO(Participant participant)
        {
            return new ParticipantDTO
            {
                Id = participant.Id,
                FullName = participant.FullName,
                Age = participant.Age,
                City = participant.City,
                CreatedAtUtc = DateTime.Now,
                UpdatedAtUtc = DateTime.Now
            };
        }
        private static Prize FromDTOToModel(CreatePrizeDTO prize, int id)
        {
            return new Prize
            {
                Id = id,
                Name = prize.Name,
                Status = PrizeStatus.InStock,
                ParticipantId = null,
                CreatedAtUtc = DateTime.Now,
                UpdatedAtUtc = DateTime.Now
            };
        }
        private static PrizeDTO FromModelToDTO(Prize prize)
        {
            return new PrizeDTO
            {
                Id = prize.Id,
                Name = prize.Name,
                Status = prize.Status,
                ParticipantId = prize.ParticipantId,
                CreatedAtUtc = DateTime.Now,
                UpdatedAtUtc = DateTime.Now
            };
        }
    }
}
