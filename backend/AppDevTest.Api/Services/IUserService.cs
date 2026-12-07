using AppDevTest.Api.Dtos;

namespace AppDevTest.Api.Services;

public interface IUserService
{
    // insert a new user and return its Id
    // throws BadRequestException (occupation not found) or ConflictException (email already used)
    Task<CreateUserResult> CreateAsync(CreateUserRequest request);
}
