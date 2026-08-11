using DoorablesApi.Controllers;
using DoorablesItems;
using DoorablesTracker.UnitTests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorablesTracker.UnitTests.Controllers;

public class ItemsControllerTests
{
    private static Item MakeItem(string name = "Bunny", Container container = Container.GalaxyPeek, int series = 1) =>
        new()
        {
            Name = name,
            Nickname = "Hoppy",
            Container = container,
            Rarity = Rarity.Rare,
            Series = series,
        };

    [Fact]
    public async Task GetItems_ReturnsAllItemsWithOwnership()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem();
        item.Owned!.Add(new Ownership(People.Hazel, 1, true));
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new ItemsController(context);
        var result = await controller.GetItems();

        var items = Assert.IsAssignableFrom<IEnumerable<Item>>(result.Value);
        var single = Assert.Single(items);
        Assert.Single(single.Owned!);
    }

    [Fact]
    public async Task GetItem_ExistingId_ReturnsItem()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem();
        item.Id = "known-id";
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new ItemsController(context);
        var result = await controller.GetItem("known-id");

        Assert.Equal("known-id", result.Value?.Id);
    }

    [Fact]
    public async Task GetItem_UnknownId_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);

        var result = await controller.GetItem("missing");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateItem_GeneratesIdFromNameContainerSeries()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);
        var item = MakeItem(name: "Bunny", container: Container.GalaxyPeek, series: 3);

        var result = await controller.CreateItem(item);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdItem = Assert.IsType<Item>(created.Value);
        Assert.Equal("Bunny_GalaxyPeek_3", createdItem.Id);
        Assert.Equal(1, await context.Items.CountAsync());
    }

    [Fact]
    public async Task CreateItem_DuplicateGeneratedId_ReturnsBadRequestAndDoesNotDuplicate()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);
        var first = MakeItem(name: "Bunny", container: Container.GalaxyPeek, series: 3);
        await controller.CreateItem(first);

        var duplicate = MakeItem(name: "Bunny", container: Container.GalaxyPeek, series: 3);
        var result = await controller.CreateItem(duplicate);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(1, await context.Items.CountAsync());
    }

    [Fact]
    public async Task UpdateItem_MismatchedId_ReturnsBadRequest()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);
        var item = MakeItem();
        item.Id = "actual-id";

        var result = await controller.UpdateItem("different-id", item);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task UpdateItem_ExistingItem_UpdatesFields()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem();
        item.Id = "known-id";
        context.Items.Add(item);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var controller = new ItemsController(context);
        var updated = MakeItem(name: "Bunny Updated");
        updated.Id = "known-id";

        var result = await controller.UpdateItem("known-id", updated);

        Assert.IsType<NoContentResult>(result);
        var stored = await context.Items.FindAsync("known-id");
        Assert.Equal("Bunny Updated", stored!.Name);
    }

    [Fact]
    public async Task UpdateItem_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);
        var item = MakeItem();
        item.Id = "missing-id";

        var result = await controller.UpdateItem("missing-id", item);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteItem_ExistingItem_RemovesIt()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var item = MakeItem();
        item.Id = "known-id";
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var controller = new ItemsController(context);
        var result = await controller.DeleteItem("known-id");

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(0, await context.Items.CountAsync());
    }

    [Fact]
    public async Task DeleteItem_UnknownItem_ReturnsNotFound()
    {
        await using var context = DbContextFactory.CreateInMemoryContext();
        var controller = new ItemsController(context);

        var result = await controller.DeleteItem("missing");

        Assert.IsType<NotFoundResult>(result);
    }
}
