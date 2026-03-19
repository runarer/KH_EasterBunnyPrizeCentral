
using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class ParticipantNotFoundException(int id) : BaseException("Resource Not Found", $"Participant with id {id} not found", HttpStatusCode.NotFound)
{
}
