using DoorablesApi.Data;
using DoorablesItems;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorablesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly DoorablesDbContext _context;

    public ItemsController(DoorablesDbContext context)
    {
        _context = context;
    }

    /// <summary>Gets every item, including each item's ownership records.</summary>
    [HttpGet]
    [ProducesResponseType<IEnumerable<Item>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Item>>> GetItems()
    {
        return await _context.Items.Include(i => i.Owned).ToListAsync();
    }

    /// <summary>Gets a single item by its id.</summary>
    /// <param name="id">The item's unique id.</param>
    [HttpGet("{id}")]
    [ProducesResponseType<Item>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Item>> GetItem(string id)
    {
        var item = await _context.Items.Include(i => i.Owned)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
        {
            return NotFound();
        }

        return item;
    }

    /// <summary>Creates a new item. Item ID is automatically generated using Name_Container_Series and will overwrite IDs if sent</summary>
    /// <param name="item">The item to create.</param>
    [HttpPost]
    [ProducesResponseType<Item>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Item>> CreateItem(Item item)
    {
        var genId = $"{item.Name}_{item.Container}_{item.Series}";
        //check if generated id already exists
        if (await ItemExists(genId))
        {
            return BadRequest($"An item with {genId} already exists. Try again.");
        }

        item.Id = genId;
        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
    }

    /// <summary>Replaces an existing item.</summary>
    /// <param name="id">The id of the item to update.</param>
    /// <param name="item">The item's new values. <see cref="Item.Id"/> must match <paramref name="id"/>.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItem(string id, Item item)
    {
        if (id != item.Id)
        {
            return BadRequest();
        }

        _context.Entry(item).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ItemExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    /// <summary>Deletes an item, along with its ownership records.</summary>
    /// <param name="id">The id of the item to delete.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteItem(string id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> ItemExists(string id)
    {
        return await _context.Items.AnyAsync(i => i.Id == id);
    }
}
