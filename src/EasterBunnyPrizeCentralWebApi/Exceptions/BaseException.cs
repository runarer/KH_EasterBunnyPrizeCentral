using System;
using System.Net;

namespace EasterBunnyPrizeCentralWebApi.Exceptions;

public class BaseException(string error, string message, HttpStatusCode statusCode) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string Error { get; } = error;
}
