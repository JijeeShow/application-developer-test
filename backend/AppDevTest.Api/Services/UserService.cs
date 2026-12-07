using AppDevTest.Api.Data;
using AppDevTest.Api.Dtos;
using AppDevTest.Api.Exceptions;
using AppDevTest.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AppDevTest.Api.Services;

public class UserService(AppDbContext db) : IUserService
{
    public async Task<CreateUserResult> CreateAsync(CreateUserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var occupationExists = await db.MasterOccupations
            .AnyAsync(o => o.Id == request.OccupationId && o.IsActive);
        if (!occupationExists)
        {
            throw new BadRequestException("Occupation not found", request.OccupationId.ToString());
        }
        var emailExists = await db.Users
            .AnyAsync(u => u.Email == email);
        if (emailExists)
        {
            throw new ConflictException("Email is already registered");
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone,
            Profile = request.Profile,
            Birthday = request.Birthday!.Value,
            OccupationId = request.OccupationId!.Value,
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(); 

        return new CreateUserResult { Id = user.Id };
    }
}
