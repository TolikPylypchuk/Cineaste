namespace Cineaste.Application.Base;

public abstract class NotFoundException(
    string? message = null,
    Exception? innerException = null)
    : Exception(message, innerException);
