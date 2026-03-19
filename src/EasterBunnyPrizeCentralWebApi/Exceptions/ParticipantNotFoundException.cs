
using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class ParticipantNotFoundException : BaseException
{

    public ParticipantNotFoundException(int id) : base($"Participant with id {id} not found", HttpStatusCode.NotFound)
    {

    }
}
