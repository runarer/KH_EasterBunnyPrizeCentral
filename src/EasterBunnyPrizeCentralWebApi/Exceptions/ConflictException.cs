using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class ConflictException(string message) : BaseException("A conflict with provided and stored data", message, HttpStatusCode.Conflict)
{
}