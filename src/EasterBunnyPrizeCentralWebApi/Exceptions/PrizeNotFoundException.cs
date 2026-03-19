
using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class PrizeNotFoundException(int id) : BaseException("Resource Not Found", $"Prize with id {id} not found", HttpStatusCode.NotFound)
{
}
