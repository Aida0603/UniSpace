using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniSpace.Models;

namespace UniSpace.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IWebHostEnvironment environment, IConfiguration configuration, ILogger logger)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Student" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await SeedConfiguredAdminAsync(scope.ServiceProvider, configuration, logger);

        if (environment.IsDevelopment() && !await db.Students.AnyAsync())
        {
            db.Students.AddRange(CreateStudents());
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedConfiguredAdminAsync(IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var created = await users.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                logger.LogError("Admin пайдаланушысын құру мүмкін болмады: {Errors}", string.Join(", ", created.Errors.Select(e => e.Code)));
                return;
            }
        }

        if (!await users.IsInRoleAsync(user, "Admin"))
        {
            var added = await users.AddToRoleAsync(user, "Admin");
            if (!added.Succeeded)
                logger.LogError("Admin рөлін тағайындау мүмкін болмады: {Errors}", string.Join(", ", added.Errors.Select(e => e.Code)));
        }
    }

    private static IEnumerable<Student> CreateStudents()
    {
        var names = new (string First, string Last, string Specialty, int Course, string Group)[]
        {
            ("Айару", "Серік", "Ақпараттық технологиялар", 1, "IT-101"),
            ("Данияр", "Омаров", "Ақпараттық технологиялар", 2, "IT-202"),
            ("Мәдина", "Әлиева", "Ақпараттық технологиялар", 3, "IT-303"),
            ("Нұрасыл", "Беков", "Ақпараттық технологиялар", 1, "IT-102"),
            ("Аружан", "Қасым", "Ақпараттық технологиялар", 4, "IT-401"),
            ("Ерасыл", "Жанұзақ", "Ақпараттық технологиялар", 2, "IT-203"),
            ("Томирис", "Нұрлан", "Ақпараттық технологиялар", 3, "IT-304"),
            ("Санжар", "Мұрат", "Бағдарламалық инженерия", 2, "SE-201"),
            ("Айсұлу", "Төлеген", "Бағдарламалық инженерия", 3, "SE-301"),
            ("Мирас", "Ермек", "Бағдарламалық инженерия", 1, "SE-101"),
            ("Іңкәр", "Сағындық", "Ақпараттық қауіпсіздік", 4, "IS-401"),
            ("Әмір", "Қайрат", "Ақпараттық қауіпсіздік", 2, "IS-202"),
            ("Кәусар", "Рахым", "Ақпараттық қауіпсіздік", 3, "IS-302"),
            ("Әлихан", "Сәбит", "Компьютерлік ғылымдар", 1, "CS-101"),
            ("Зере", "Мақсат", "Компьютерлік ғылымдар", 2, "CS-202"),
            ("Арман", "Иманов", "Графикалық дизайн", 3, "GD-301"),
            ("Назерке", "Бақыт", "Графикалық дизайн", 1, "GD-102"),
            ("Рамазан", "Есен", "Экономика", 4, "EC-401"),
            ("Аяла", "Дәулет", "Экономика", 2, "EC-201"),
            ("Темірлан", "Асқар", "Математика", 3, "MA-301")
        };

        return names.Select(x => new Student
        {
            FirstName = x.First, LastName = x.Last, Specialty = x.Specialty,
            Course = x.Course, GroupName = x.Group
        });
    }
}
