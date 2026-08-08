using DoorablesApi.Data;
using DoorablesItems;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorablesApi.Controllers;

// Ownership has no independent identity of its own - it's a collection owned by Item,
// so these routes are nested under the parent item and keyed by the owning person.
[ApiController]
[Route("api/items/{itemId}/[controller]")]
public class OwnershipController : ControllerBase
{
    private readonly DoorablesDbContext _context;

    public OwnershipController(DoorablesDbContext context)
    {
        _context = context;
    }

    /// <summary>Gets every ownership record for an item.</summary>
    /// <param name="itemId">The id of the parent item.</param>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Ownership>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Ownership>>> GetOwnership(string itemId)
    {
        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return NotFound();
        }

        return item.Owned;
    }

    /// <summary>Gets a single item's ownership record for one person.</summary>
    /// <param name="itemId">The id of the parent item.</param>
    /// <param name="person">The person whose ownership record to return.</param>
    [HttpGet("{person}")]
    [ProducesResponseType<Ownership>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Ownership>> GetOwnership(string itemId, People person)
    {
        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return NotFound();
        }

        var ownership = item.Owned.FirstOrDefault(o => o.Name == person);
        if (ownership is null)
        {
            return NotFound();
        }

        return ownership;
    }

    /// <summary>Adds a new ownership record to an item.</summary>
    /// <param name="itemId">The id of the parent item.</param>
    /// <param name="ownership">The ownership record to add.</param>
    [HttpPost]
    [ProducesResponseType<Ownership>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Ownership>> CreateOwnership(string itemId, Ownership ownership)
    {
        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return NotFound();
        }

        item.Owned.Add(ownership);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOwnership), new { itemId, person = ownership.Name }, ownership);
    }

    /// <summary>Updates an item's ownership record for one person.</summary>
    /// <param name="itemId">The id of the parent item.</param>
    /// <param name="person">The person whose record to update. Must match <paramref name="ownership"/>'s <see cref="Ownership.Name"/>.</param>
    /// <param name="ownership">The ownership record's new values.</param>
    [HttpPut("{person}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOwnership(string itemId, People person, Ownership ownership)
    {
        if (person != ownership.Name)
        {
            return BadRequest();
        }

        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return NotFound();
        }

        var existing = item.Owned.FirstOrDefault(o => o.Name == person);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Quantity = ownership.Quantity;
        existing.CurrentlyOwned = ownership.CurrentlyOwned;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Removes an item's ownership record for one person.</summary>
    /// <param name="itemId">The id of the parent item.</param>
    /// <param name="person">The person whose record to remove.</param>
    [HttpDelete("{person}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOwnership(string itemId, People person)
    {
        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return NotFound();
        }

        var existing = item.Owned.FirstOrDefault(o => o.Name == person);
        if (existing is null)
        {
            return NotFound();
        }

        item.Owned.Remove(existing);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
