using AppDevTest.Api.Dtos;
using AppDevTest.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AppDevTest.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateUserResult>> Create(CreateUserRequest request)
    {
        var result = await users.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }
}
