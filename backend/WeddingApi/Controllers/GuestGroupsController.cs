using Microsoft.AspNetCore.Mvc;
using WeddingApi.Data;
using WeddingApi.Service;

namespace WeddingApi.Controllers;

[ApiController]
[Route("api/guest-groups")]
public sealed class GuestGroupsController(GuestService guestService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<GuestGroup>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await guestService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GuestGroup>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var group = await guestService.GetByIdAsync(id, cancellationToken);

        return group is null ? NotFound() : Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<GuestGroup>> Create(
        CreateGuestGroupRequest request,
        CancellationToken cancellationToken)
    {
        var group = await guestService.CreateAsync(request.Name, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GuestGroup>> Update(
        Guid id,
        UpdateGuestGroupRequest request,
        CancellationToken cancellationToken)
    {
        var guestData = request.Guests.Select(guest => new UpdateGuestData(
            guest.Id,
            guest.Name,
            guest.Email,
            guest.IsAttending,
            guest.DietaryRestrictions)).ToList();

        try
        {
            var group = await guestService.UpdateAsync(
                id,
                request.Name,
                guestData,
                cancellationToken);

            return group is null ? NotFound() : Ok(group);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}

public sealed record CreateGuestGroupRequest(string Name);

public sealed class UpdateGuestGroupRequest
{
    public string Name { get; set; } = string.Empty;
    public List<UpdateGuestRequest> Guests { get; set; } = [];
}

public sealed class UpdateGuestRequest
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsAttending { get; set; }
    public string? DietaryRestrictions { get; set; }
}