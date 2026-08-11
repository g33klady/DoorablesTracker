using DoorablesApi.Controllers;
using DoorablesTracker.UnitTests.TestHelpers;
using Microsoft.AspNetCore.Mvc;

namespace DoorablesTracker.UnitTests.Controllers;

public class ImagesControllerTests : IDisposable
{
    private readonly string _webRoot;
    private readonly ImagesController _controller;

    public ImagesControllerTests()
    {
        _webRoot = Path.Combine(Path.GetTempPath(), "DoorablesTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_webRoot);
        _controller = new ImagesController(new FakeWebHostEnvironment { WebRootPath = _webRoot });
    }

    public void Dispose()
    {
        if (Directory.Exists(_webRoot))
        {
            Directory.Delete(_webRoot, recursive: true);
        }
    }

    [Fact]
    public async Task UploadImage_ValidPng_SavesFileAndReturnsPath()
    {
        var file = FormFileFactory.Create([1, 2, 3], "picture.png", "image/png");

        var result = await _controller.UploadImage(file);

        var created = Assert.IsType<CreatedResult>(result.Result);
        var uploaded = Assert.IsType<UploadedImage>(created.Value);
        Assert.StartsWith("/images/", uploaded.Path);
        Assert.EndsWith(".png", uploaded.Path);

        var savedFilePath = Path.Combine(_webRoot, "images", Path.GetFileName(uploaded.Path));
        Assert.True(File.Exists(savedFilePath));
    }

    [Fact]
    public async Task UploadImage_ValidJpg_Succeeds()
    {
        var file = FormFileFactory.Create([1, 2, 3], "picture.jpg", "image/jpeg");

        var result = await _controller.UploadImage(file);

        Assert.IsType<CreatedResult>(result.Result);
    }

    [Fact]
    public async Task UploadImage_EmptyFile_ReturnsBadRequest()
    {
        var file = FormFileFactory.Create([], "picture.png", "image/png");

        var result = await _controller.UploadImage(file);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task UploadImage_TooLarge_ReturnsBadRequest()
    {
        var file = FormFileFactory.Create(new byte[6 * 1024 * 1024], "picture.png", "image/png");

        var result = await _controller.UploadImage(file);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Theory]
    [InlineData("picture.txt", "text/plain")]
    [InlineData("picture.gif", "image/gif")]
    [InlineData("picture.png", "text/plain")]
    public async Task UploadImage_DisallowedExtensionOrContentType_ReturnsBadRequest(string fileName, string contentType)
    {
        var file = FormFileFactory.Create([1, 2, 3], fileName, contentType);

        var result = await _controller.UploadImage(file);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
