using AppDevTest.Api.Dtos;

namespace AppDevTest.Api.Services;

public interface IOccupationService
{
    // active occupations, ordered by Id
    Task<List<OccupationDto>> GetActiveAsync();
}
