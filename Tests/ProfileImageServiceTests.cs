using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using SkiaSharp;
using UniSpace.Services;

namespace UniSpace.Tests;

public sealed class ProfileImageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "unispace-tests", Guid.NewGuid().ToString("N"));
    private readonly ProfileImageService _service;

    public ProfileImageServiceTests()
    {
        Directory.CreateDirectory(_root);
        _service = new ProfileImageService(new TestEnvironment(_root), NullLogger<ProfileImageService>.Instance);
    }

    [Fact] public async Task T13_AcceptsValidJpeg() => Assert.True((await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Jpeg), "a.jpg", "image/jpeg"))).Succeeded);
    [Fact] public async Task T14_AcceptsValidPng() => Assert.True((await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Png), "a.png", "image/png"))).Succeeded);
    [Fact] public async Task T15_AcceptsExactlyTwoMegabytes()
    {
        var image = CreateImage(SKEncodedImageFormat.Png);
        Array.Resize(ref image, (int)ProfileImageService.MaxFileSize);
        Assert.True((await _service.SaveAsync(File(image, "exact.png", "image/png"))).Succeeded);
    }
    [Fact] public async Task T16_RejectsOverTwoMegabytes() { var bytes = new byte[ProfileImageService.MaxFileSize + 1]; Assert.False((await _service.SaveAsync(File(bytes, "large.png", "image/png"))).Succeeded); }
    [Fact] public async Task T17_RejectsForbiddenExtension() => Assert.False((await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Png), "a.svg", "image/png"))).Succeeded);
    [Fact] public async Task T18_RejectsRenamedFakePng() => Assert.False((await _service.SaveAsync(File("not an image"u8.ToArray(), "a.png", "image/png"))).Succeeded);
    [Fact] public async Task T19_RejectsMismatchedMime() => Assert.False((await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Png), "a.png", "image/jpeg"))).Succeeded);
    [Fact] public async Task T20_RejectsEmptyFile() => Assert.False((await _service.SaveAsync(File([], "a.png", "image/png"))).Succeeded);
    [Fact] public async Task T24_UsesGuidFileName()
    {
        var result = await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Png), "../../evil.png", "image/png"));
        Assert.True(result.Succeeded);
        Assert.Matches("^/uploads/students/[0-9a-f]{32}\\.png$", result.RelativePath!);
    }
    [Fact] public async Task DeleteOnlyRemovesUploadFile()
    {
        var result = await _service.SaveAsync(File(CreateImage(SKEncodedImageFormat.Png), "a.png", "image/png"));
        Assert.True(_service.Exists(result.RelativePath));
        await _service.DeleteAsync(result.RelativePath);
        Assert.False(_service.Exists(result.RelativePath));
        var outside = Path.Combine(_root, "outside.txt"); await System.IO.File.WriteAllTextAsync(outside, "safe");
        await _service.DeleteAsync("/outside.txt"); Assert.True(System.IO.File.Exists(outside));
    }

    private static byte[] CreateImage(SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(8, 8);
        bitmap.Erase(SKColors.Coral);
        using var data = bitmap.Encode(format, 90);
        return data.ToArray();
    }

    private static FormFile File(byte[] bytes, string name, string mime) => new(new MemoryStream(bytes), 0, bytes.Length, "ProfileImage", name)
    { Headers = new HeaderDictionary(), ContentType = mime };

    public void Dispose() { if (Directory.Exists(_root)) Directory.Delete(_root, true); }

    private sealed class TestEnvironment(string root) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "UniSpace.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = root;
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = root;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
