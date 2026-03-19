
using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class PrizeNotFoundException : BaseException
{
    public PrizeNotFoundException(int id) : base($"Prize with id {id} not found", HttpStatusCode.NotFound)
    {

    }

}
