using DoorablesItems;
using Microsoft.AspNetCore.Mvc;

namespace DoorablesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    /// <summary>Gets the valid values for enum-backed item fields, for populating client-side dropdowns.</summary>
    [HttpGet("enums")]
    [ProducesResponseType<EnumMetadata>(StatusCodes.Status200OK)]
    public ActionResult<EnumMetadata> GetEnums()
    {
        return new EnumMetadata(
            Enum.GetNames<Container>(),
            Enum.GetNames<Rarity>(),
            Enum.GetNames<People>());
    }
}

public record EnumMetadata(string[] Containers, string[] Rarities, string[] People);
