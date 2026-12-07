using AppDevTest.Api.Data;
using AppDevTest.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AppDevTest.Api.Services;

public class OccupationService(AppDbContext db) : IOccupationService
{
    public async Task<List<OccupationDto>> GetActiveAsync()
    {
        return await db.MasterOccupations
            .AsNoTracking()
            .Where(o => o.IsActive)
            .OrderBy(o => o.Id)
            .Select(o => new OccupationDto(o.Id, o.NameTh, o.NameEn))
            .ToListAsync();
    }
}
