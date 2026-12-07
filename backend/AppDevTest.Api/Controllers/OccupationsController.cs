using AppDevTest.Api.Dtos;
using AppDevTest.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AppDevTest.Api.Controllers;

[ApiController]
[Route("api/occupations")]
public class OccupationsController(IOccupationService occupations) : ControllerBase
{
    [HttpGet("list")]
    public Task<List<OccupationDto>> GetAll() => occupations.GetActiveAsync();
}
