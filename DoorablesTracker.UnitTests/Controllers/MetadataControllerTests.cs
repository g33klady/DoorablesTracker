using DoorablesApi.Controllers;
using DoorablesItems;

namespace DoorablesTracker.UnitTests.Controllers;

public class MetadataControllerTests
{
    [Fact]
    public void GetEnums_ReturnsAllEnumNames()
    {
        var controller = new MetadataController();

        var result = controller.GetEnums();

        var metadata = Assert.IsType<EnumMetadata>(result.Value);
        Assert.Equal(Enum.GetNames<Container>(), metadata.Containers);
        Assert.Equal(Enum.GetNames<Rarity>(), metadata.Rarities);
        Assert.Equal(Enum.GetNames<People>(), metadata.People);
    }
}
