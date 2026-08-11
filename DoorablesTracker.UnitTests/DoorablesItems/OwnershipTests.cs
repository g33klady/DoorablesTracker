using DoorablesItems;

namespace DoorablesTracker.UnitTests.DoorablesItems;

public class OwnershipTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var ownership = new Ownership(People.Daniel, 3, false);

        Assert.Equal(People.Daniel, ownership.Name);
        Assert.Equal(3, ownership.Quantity);
        Assert.False(ownership.CurrentlyOwned);
    }

    [Fact]
    public void DefaultConstructor_LeavesDefaultValues()
    {
        var ownership = new Ownership();

        Assert.Equal(default, ownership.Name);
        Assert.Equal(0, ownership.Quantity);
        Assert.False(ownership.CurrentlyOwned);
    }
}
