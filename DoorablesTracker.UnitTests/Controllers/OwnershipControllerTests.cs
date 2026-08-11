using DoorablesApi.Controllers;
using DoorablesItems;
using DoorablesTracker.UnitTests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorablesTracker.UnitTests.Controllers;

public class OwnershipControllerTests
{
    private static Item MakeItem(string id) => new()
    {
        Id = id,
        Name = "Bunny",
        Nickname = "Hoppy",
        Container = Container.GalaxyPeek,
        Rarity = Rarity.Rare,
        Series = 1,
    };

    [Fact]
    public async Task GetOwnership_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new OwnershipController(context);

        var result = await controller.GetOwnership("missing");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetOwnership_ReturnsAllRecordsForItem()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        item.Owned!.Add(new Ownership(People.Hazel, 2, true));
        item.Owned.Add(new Ownership(People.Daniel, 1, false));
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.GetOwnership("item-1");

        Assert.Equal(2, result.Value?.Count());
    }

    [Fact]
    public async Task GetOwnershipForPerson_Existing_ReturnsRecord()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        item.Owned!.Add(new Ownership(People.Hazel, 2, true));
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.GetOwnership("item-1", People.Hazel);

        Assert.Equal(2, result.Value?.Quantity);
    }

    [Fact]
    public async Task GetOwnershipForPerson_Missing_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.GetOwnership("item-1", People.Hilary);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateOwnership_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new OwnershipController(context);

        var result = await controller.CreateOwnership("missing", new Ownership(People.Hazel, 1, true));

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateOwnership_AddsRecordToItem()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.CreateOwnership("item-1", new Ownership(People.Hazel, 2, true));

        Assert.IsType<CreatedAtActionResult>(result.Result);
        var stored = await context.Items.Include(i => i.Owned).FirstAsync(i => i.Id == "item-1");
        Assert.Single(stored.Owned!);
    }

    [Fact]
    public async Task UpdateOwnership_MismatchedPerson_ReturnsBadRequest()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new OwnershipController(context);

        var result = await controller.UpdateOwnership("item-1", People.Hazel, new Ownership(People.Daniel, 1, true));

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateOwnership_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new OwnershipController(context);

        var result = await controller.UpdateOwnership("missing", People.Hazel, new Ownership(People.Hazel, 1, true));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateOwnership_UnknownPerson_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.UpdateOwnership("item-1", People.Hazel, new Ownership(People.Hazel, 1, true));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateOwnership_ExistingRecord_UpdatesFields()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        item.Owned!.Add(new Ownership(People.Hazel, 1, false));
        context.Items.Add(item);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var controller = new OwnershipController(context);
        var result = await controller.UpdateOwnership("item-1", People.Hazel, new Ownership(People.Hazel, 5, true));

        Assert.IsType<NoContentResult>(result);
        var stored = await context.Items.Include(i => i.Owned).FirstAsync(i => i.Id == "item-1");
        var record = Assert.Single(stored.Owned!);
        Assert.Equal(5, record.Quantity);
        Assert.True(record.CurrentlyOwned);
    }

    [Fact]
    public async Task DeleteOwnership_ExistingRecord_RemovesIt()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        item.Owned!.Add(new Ownership(People.Hazel, 1, true));
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.DeleteOwnership("item-1", People.Hazel);

        Assert.IsType<NoContentResult>(result);
        var stored = await context.Items.Include(i => i.Owned).FirstAsync(i => i.Id == "item-1");
        Assert.Empty(stored.Owned!);
    }

    [Fact]
    public async Task DeleteOwnership_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new OwnershipController(context);

        var result = await controller.DeleteOwnership("missing", People.Hazel);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteOwnership_UnknownPerson_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem("item-1");
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new OwnershipController(context);
        var result = await controller.DeleteOwnership("item-1", People.Hazel);

        Assert.IsType<NotFoundResult>(result);
    }
}
