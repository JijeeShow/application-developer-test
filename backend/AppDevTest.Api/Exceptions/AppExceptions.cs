namespace AppDevTest.Api.Exceptions;


public class BadRequestException(string message, string? field = null) : Exception(message)
{
    public string? Field { get; } = field;
}

// 404 : the thing asked for does not exist
public class NotFoundException(string message) : Exception(message);

// 409 : clashes with data that already exists, e.g. duplicate email
public class ConflictException(string message) : Exception(message);
