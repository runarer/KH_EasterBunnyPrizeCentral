using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class ConflictException : BaseException
{
    public ConflictException(string message) : base(message, HttpStatusCode.NotFound)
    {

    }

}