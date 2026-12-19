using Microsoft.EntityFrameworkCore;
using WeddingApi.Data;

namespace WeddingApi.Service;

public sealed class GuestService(AppDbContext context)
{
    public Task<List<GuestGroup>> GetAllAsync(CancellationToken cancellationToken)
    {
        return context.GuestGroups
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<GuestGroup?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return context.GuestGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(group => group.Id == id, cancellationToken);
    }

    public async Task<GuestGroup> CreateAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var group = new GuestGroup
        {
            Id = Guid.NewGuid(),
            Name = name
        };

        context.GuestGroups.Add(group);
        await context.SaveChangesAsync(cancellationToken);

        return group;
    }

    public async Task<GuestGroup?> UpdateAsync(
        Guid id,
        string name,
        IReadOnlyCollection<UpdateGuestData> guests,
        CancellationToken cancellationToken)
    {
        var group = await context.GuestGroups
            .Include(group => group.Guests)
            .FirstOrDefaultAsync(group => group.Id == id, cancellationToken);

        if (group is null)
        {
            return null;
        }

        var matchedGuestIds = new HashSet<Guid>();
        var guestIds = guests
            .Where(guest => guest.Id.HasValue && guest.Id.Value != Guid.Empty)
            .Select(guest => guest.Id!.Value)
            .ToList();

        if (guestIds.Count != guestIds.Distinct().Count())
        {
            throw new ArgumentException("A guest ID cannot be provided more than once.");
        }

        var duplicateNames = guests
            .Where(guest => !guest.Id.HasValue || guest.Id.Value == Guid.Empty)
            .GroupBy(guest => guest.Name, StringComparer.OrdinalIgnoreCase)
            .Where(grouping => grouping.Count() > 1)
            .Select(grouping => grouping.Key)
            .ToList();

        if (duplicateNames.Count > 0)
        {
            throw new ArgumentException("Guest names must be unique when no ID is provided.");
        }

        group.Name = name;

        foreach (var guestData in guests)
        {
            Guest guest;
            var hasId = guestData.Id.HasValue && guestData.Id.Value != Guid.Empty;

            if (hasId)
            {
                var guestId = guestData.Id!.Value;
                guest = await context.Guests.FindAsync([guestId], cancellationToken)
                    ?? new Guest { Id = guestId };

                matchedGuestIds.Add(guestId);
            }
            else
            {
                guest = group.Guests.FirstOrDefault(existingGuest =>
                    string.Equals(existingGuest.Name, guestData.Name, StringComparison.OrdinalIgnoreCase))
                    ?? new Guest { Id = Guid.NewGuid() };
            }

            guest.Name = guestData.Name;
            guest.Email = guestData.Email;
            guest.IsAttending = guestData.IsAttending;
            guest.DietaryRestrictions = guestData.DietaryRestrictions;
            guest.GuestGroup = group;
            guest.GuestGroupId = group.Id;

            if (guest.Id == Guid.Empty)
            {
                guest.Id = Guid.NewGuid();
            }

            if (context.Entry(guest).State == EntityState.Detached)
            {
                context.Guests.Add(guest);
                group.Guests.Add(guest);
            }

            if (!hasId)
            {
                matchedGuestIds.Add(guest.Id);
            }
        }

        foreach (var guest in group.Guests.Where(guest => !matchedGuestIds.Contains(guest.Id)).ToList())
        {
            guest.GuestGroup = null;
            guest.GuestGroupId = null;
        }

        await context.SaveChangesAsync(cancellationToken);
        return group;
    }
}

public sealed record UpdateGuestData(
    Guid? Id,
    string Name,
    string Email,
    bool IsAttending,
    string? DietaryRestrictions);