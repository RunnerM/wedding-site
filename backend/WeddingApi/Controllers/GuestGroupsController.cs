using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeddingApi.Data;

namespace WeddingApi.Controllers;

[ApiController]
[Route("api/guest-groups")]
public sealed class GuestGroupsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GuestGroup>>> GetAll(
        CancellationToken cancellationToken)
    {
        var groups = await context.GuestGroups
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Ok(groups);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GuestGroup>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var group = await context.GuestGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

        return group is null ? NotFound() : Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<GuestGroup>> Create(
        CreateGuestGroupRequest request,
        CancellationToken cancellationToken)
    {
        var group = new GuestGroup
        {
            Id = Guid.NewGuid(),
            Name = request.Name
        };

        context.GuestGroups.Add(group);
        await context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }
}

public sealed record CreateGuestGroupRequest(string Name);