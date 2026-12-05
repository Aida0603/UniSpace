using Microsoft.Playwright;
using SkiaSharp;

var baseUrl = args.ElementAtOrDefault(0) ?? "http://127.0.0.1:5086";
var email = args.ElementAtOrDefault(1) ?? throw new ArgumentException("Admin email is required.");
var password = args.ElementAtOrDefault(2) ?? throw new ArgumentException("Admin password is required.");
var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
var screenshots = Path.Combine(projectRoot, "docs", "screenshots");
Directory.CreateDirectory(screenshots);
var temp = Path.Combine(Path.GetTempPath(), $"unispace-shot-{Guid.NewGuid():N}");
Directory.CreateDirectory(temp);

try
{
    var validImage = Path.Combine(temp, "avatar.png");
    using (var bitmap = new SKBitmap(480, 480))
    {
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(new SKColor(30, 58, 95));
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        await using var file = File.Create(validImage);
        data.SaveTo(file);
    }
    var textFile = Path.Combine(temp, "invalid.txt");
    await File.WriteAllTextAsync(textFile, "Бұл сурет емес");
    var fakePng = Path.Combine(temp, "fake.png");
    await File.WriteAllTextAsync(fakePng, "not a png image");
    var largePng = Path.Combine(temp, "large.png");
    var large = new byte[2_097_153];
    await File.WriteAllBytesAsync(largePng, large);

    using var playwright = await Playwright.CreateAsync();
    await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "chrome", Headless = true });
    var page = await browser.NewPageAsync(new BrowserNewPageOptions { ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }, DeviceScaleFactor = 1 });
    page.SetDefaultTimeout(15_000);

    await page.GotoAsync($"{baseUrl}/Account/Login");
    await page.Locator("#Email").FillAsync(email);
    await page.Locator("#Password").FillAsync(password);
    await page.GetByRole(AriaRole.Button, new() { Name = "Кіру", Exact = true }).ClickAsync();
    await page.WaitForURLAsync($"{baseUrl}/");
    await Shot(page, "01-dashboard.png");

    await page.GotoAsync($"{baseUrl}/Students");
    await Shot(page, "02-students-page-1.png");
    await page.GotoAsync($"{baseUrl}/Students?pageNumber=2");
    await Shot(page, "03-students-page-2.png");
    await page.GotoAsync($"{baseUrl}/Students?searchString={Uri.EscapeDataString("Математика")}");
    await Shot(page, "04-search-results.png");
    await page.GotoAsync($"{baseUrl}/Students?searchString={Uri.EscapeDataString("Белгісіз мамандық")}");
    await Shot(page, "05-empty-search-results.png");
    await page.GotoAsync($"{baseUrl}/Students?searchString={Uri.EscapeDataString("Ақпараттық технологиялар")}&pageNumber=2");
    await Shot(page, "06-search-pagination.png");

    await page.GotoAsync($"{baseUrl}/Students/Create");
    await FillStudent(page, "Аида", "Тестова", validImage);
    await Shot(page, "07-successful-avatar-upload.png");
    await page.GetByRole(AriaRole.Button, new() { Name = "Сақтау", Exact = true }).ClickAsync();
    await page.WaitForURLAsync("**/Students/Details/**");
    await Shot(page, "08-student-profile.png");

    await page.GotoAsync($"{baseUrl}/Students/Create");
    await FillStudent(page, "Қате", "Кеңейтім", textFile);
    await page.GetByRole(AriaRole.Button, new() { Name = "Сақтау", Exact = true }).ClickAsync();
    await page.GetByText("Тек JPEG және PNG форматындағы суреттерге рұқсат етіледі.").WaitForAsync();
    await Shot(page, "09-invalid-file-extension.png");

    await page.GotoAsync($"{baseUrl}/Students/Create");
    await FillStudent(page, "Үлкен", "Файл", largePng);
    await page.GetByRole(AriaRole.Button, new() { Name = "Сақтау", Exact = true }).ClickAsync();
    await page.GetByText("Суреттің өлшемі 2 МБ-тан аспауы керек.").WaitForAsync();
    await Shot(page, "10-file-size-limit.png");

    await page.GotoAsync($"{baseUrl}/Students/Create");
    await FillStudent(page, "Жалған", "Сурет", fakePng);
    await page.GetByRole(AriaRole.Button, new() { Name = "Сақтау", Exact = true }).ClickAsync();
    await page.GetByText("Таңдалған файлдың түрі мен мазмұны сәйкес емес.").WaitForAsync();
    await Shot(page, "11-invalid-image-content.png");

    await page.SetViewportSizeAsync(390, 844);
    await page.GotoAsync($"{baseUrl}/Students");
    await Shot(page, "13-mobile-responsive.png");
    await page.SetViewportSizeAsync(1920, 1080);

    await page.GetByRole(AriaRole.Button, new() { Name = "Шығу", Exact = true }).ClickAsync();
    await page.GotoAsync($"{baseUrl}/Account/Register");
    var studentEmail = $"student-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}@example.test";
    var studentPassword = $"S{Guid.NewGuid():N}!aA1";
    await page.Locator("#Email").FillAsync(studentEmail);
    await page.Locator("#Password").FillAsync(studentPassword);
    await page.Locator("#ConfirmPassword").FillAsync(studentPassword);
    await page.GetByRole(AriaRole.Button, new() { Name = "Тіркелу", Exact = true }).ClickAsync();
    await page.GotoAsync($"{baseUrl}/Students/Create");
    await page.WaitForURLAsync("**/Account/AccessDenied**");
    await Shot(page, "14-access-denied.png");

    Console.WriteLine($"Captured {Directory.GetFiles(screenshots, "*.png").Length} real browser screenshots in {screenshots}");
}
finally
{
    if (Directory.Exists(temp)) Directory.Delete(temp, true);
}

static async Task FillStudent(IPage page, string firstName, string lastName, string file)
{
    await page.Locator("#FirstName").FillAsync(firstName);
    await page.Locator("#LastName").FillAsync(lastName);
    await page.Locator("#Specialty").FillAsync("Бағдарламалық инженерия");
    await page.Locator("#Course").FillAsync("3");
    await page.Locator("#GroupName").FillAsync("SE-306");
    await page.Locator("#ProfileImage").SetInputFilesAsync(file);
}

static Task Shot(IPage page, string fileName) => page.ScreenshotAsync(new PageScreenshotOptions
{
    Path = Path.Combine(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..")), "docs", "screenshots", fileName),
    FullPage = false
});
