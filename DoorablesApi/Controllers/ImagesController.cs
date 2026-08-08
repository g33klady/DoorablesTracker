using Microsoft.AspNetCore.Mvc;

namespace DoorablesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase) { "image/jpeg", "image/png" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly IWebHostEnvironment _environment;

    public ImagesController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>Uploads a .jpg or .png image and returns the path to store on an item's Picture field.</summary>
    /// <param name="file">The image file, as multipart/form-data.</param>
    [HttpPost]
    [ProducesResponseType<UploadedImage>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UploadedImage>> UploadImage(IFormFile file)
    {
        if (file.Length == 0)
        {
            return BadRequest("No file was uploaded.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return BadRequest("File exceeds the 5 MB limit.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(file.ContentType))
        {
            return BadRequest("Only .jpg and .png files are allowed.");
        }

        var imagesFolder = Path.Combine(_environment.WebRootPath, "images");
        Directory.CreateDirectory(imagesFolder);

        // Generate the on-disk filename ourselves - never trust the client-supplied filename for path construction.
        var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";
        var filePath = Path.Combine(imagesFolder, fileName);

        await using (var stream = System.IO.File.Create(filePath))
        {
            await file.CopyToAsync(stream);
        }

        var path = $"/images/{fileName}";
        return Created(path, new UploadedImage(path));
    }
}

public record UploadedImage(string Path);
