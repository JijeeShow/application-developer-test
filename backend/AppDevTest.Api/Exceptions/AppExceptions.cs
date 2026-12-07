namespace AppDevTest.Api.Exceptions;

// Throw these from services; GlobalExceptionHandler turns them into HTTP responses.

// 400 : the request data is wrong. Pass field to point at one input, e.g. "OccupationId"
public class BadRequestException(string message, string? field = null) : Exception(message)
{
    public string? Field { get; } = field;
}

// 404 : the thing asked for does not exist
public class NotFoundException(string message) : Exception(message);

// 409 : clashes with data that already exists, e.g. duplicate email
public class ConflictException(string message) : Exception(message);
