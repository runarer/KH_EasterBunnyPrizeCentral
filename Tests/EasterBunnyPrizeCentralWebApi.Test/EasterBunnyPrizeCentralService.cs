
using EasterBunnyPrizeCentralWebApi.DTO.RequestResponse;

namespace EasterBunnyPrizeCentralWebApi.Test;

public class EasterBunnyPrizeCentralService
{
    [Fact]
    public async Task AssignPrize_AssignPrizeThatsInStock_ReturnOk()
    {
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
}
