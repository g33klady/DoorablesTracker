using Microsoft.AspNetCore.Http;

namespace DoorablesTracker.UnitTests.TestHelpers;

public static class FormFileFactory
{
    public static IFormFile Create(byte[] content, string fileName, string contentType)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, content.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType,
        };
    }
}
