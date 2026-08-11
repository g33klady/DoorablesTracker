using DoorablesItems;

namespace DoorablesTracker.UnitTests.DoorablesItems;

public class ItemTests
{
    [Fact]
    public void DefaultConstructor_DefaultsIdAndPictureToEmptyString()
    {
        var item = new Item
        {
            Name = "Bunny",
            Nickname = "Hoppy",
            Container = Container.GalaxyPeek,
            Rarity = Rarity.Rare,
            Series = 1,
        };

        Assert.Equal(string.Empty, item.Id);
        Assert.Equal(string.Empty, item.Picture);
        Assert.NotNull(item.Owned);
        Assert.Empty(item.Owned!);
    }

    [Fact]
    public void ParameterizedConstructor_SetsAllProperties()
    {
        var owned = new List<Ownership> { new(People.Hazel, 1, true) };

        var item = new Item("id1", "/images/pic.png", "Bunny", "Hoppy", Container.WideScreen, Rarity.Common, 2, owned);

        Assert.Equal("id1", item.Id);
        Assert.Equal("/images/pic.png", item.Picture);
        Assert.Equal("Bunny", item.Name);
        Assert.Equal("Hoppy", item.Nickname);
        Assert.Equal(Container.WideScreen, item.Container);
        Assert.Equal(Rarity.Common, item.Rarity);
        Assert.Equal(2, item.Series);
        Assert.Same(owned, item.Owned);
    }

    [Fact]
    public void ParameterizedConstructor_WithNullOwned_DefaultsToEmptyList()
    {
        var item = new Item("id1", "", "Bunny", "Hoppy", Container.GalacticCruiser, Rarity.SpecialEdition, 1, null);

        Assert.NotNull(item.Owned);
        Assert.Empty(item.Owned!);
    }
}
