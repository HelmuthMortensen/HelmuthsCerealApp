using HelmuthsCerealApp.Data;
using HelmuthsCerealApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelmuthsCerealApp.Controllers;

[ApiController]
[Route("api/cereals")]
public sealed class CerealsApiController : ControllerBase
{
    private readonly CerealDbContext _db;

    public CerealsApiController(CerealDbContext db)
    {
        _db = db;
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<Cereal>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var cereal = await _db.Cereals
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (cereal is null)
        {
            return NotFound();
        }

        return Ok(cereal);
    }
}