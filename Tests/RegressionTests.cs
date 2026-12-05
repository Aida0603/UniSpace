using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using UniSpace.Controllers;
using UniSpace.Data;
using UniSpace.Models;
using UniSpace.Services;
using UniSpace.ViewModels;

namespace UniSpace.Tests;

public sealed class RegressionTests
{
    [Fact]
    public void T21_AvatarIsOptional() => Assert.Null(new CreateStudentViewModel().ProfileImage);

    [Fact]
    public async Task T22_NewAvatarPathReplacesOldPath()
    {
        await using var fixture = await DbFixture.CreateAsync();
        var student = fixture.Db.Students.Single();
        student.ProfileImagePath = "/uploads/students/old.png";
        await fixture.Db.SaveChangesAsync();
        var images = new RecordingImageService { SaveResult = new(true, "/uploads/students/new.png") };
        var controller = Controller(fixture.Db, images);
        var model = Model(student.Id, FormFile("new.png"));
        var result = await controller.Edit(student.Id, model, default);
        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("/uploads/students/new.png", fixture.Db.Students.Single().ProfileImagePath);
        Assert.Contains("/uploads/students/old.png", images.Deleted);
    }

    [Fact]
    public async Task T23_InvalidImageDoesNotCreateStudent()
    {
        await using var fixture = await DbFixture.CreateAsync();
        var initial = await fixture.Db.Students.CountAsync();
        var images = new RecordingImageService { SaveResult = new(false, ErrorMessage: "Жарамсыз сурет") };
        var controller = Controller(fixture.Db, images);
        var result = await controller.Create(Model(0, FormFile("bad.png")), default);
        Assert.IsType<ViewResult>(result);
        Assert.Equal(initial, await fixture.Db.Students.CountAsync());
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task T25_DeleteRemovesAvatarAfterDatabaseRow()
    {
        await using var fixture = await DbFixture.CreateAsync();
        var student = fixture.Db.Students.Single();
        student.ProfileImagePath = "/uploads/students/avatar.png";
        await fixture.Db.SaveChangesAsync();
        var images = new RecordingImageService();
        var controller = Controller(fixture.Db, images);
        await controller.DeleteConfirmed(student.Id, default);
        Assert.Empty(fixture.Db.Students);
        Assert.Contains(student.ProfileImagePath, images.Deleted);
    }

    [Fact]
    public void T27_MutationEndpointsUseCsrfAndRoleProtection()
    {
        var mutations = typeof(StudentsController).GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(m => m.Name is "Create" or "Edit" or "DeleteConfirmed" && m.GetCustomAttribute<HttpPostAttribute>() is not null);
        Assert.All(mutations, method =>
        {
            Assert.NotNull(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
            Assert.Equal("Admin", method.GetCustomAttribute<AuthorizeAttribute>()?.Roles);
        });
        var logout = typeof(AccountController).GetMethod("Logout")!;
        Assert.NotNull(logout.GetCustomAttribute<HttpPostAttribute>());
        Assert.NotNull(logout.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public async Task T28_InitialMigrationAppliesToCleanDatabase()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options);
        await db.Database.MigrateAsync();
        Assert.Contains((await db.Database.GetAppliedMigrationsAsync()), x => x.EndsWith("_InitialCreate"));
        Assert.True(await db.Database.CanConnectAsync());
    }

    private static EditStudentViewModel Model(int id, IFormFile image) => new()
    {
        Id = id, FirstName = "Жаңа", LastName = "Студент", Specialty = "Математика",
        Course = 2, GroupName = "MA-2", ProfileImage = image
    };

    private static FormFile FormFile(string name) => new(new MemoryStream([1]), 0, 1, "ProfileImage", name)
    { Headers = new HeaderDictionary(), ContentType = "image/png" };

    private static StudentsController Controller(ApplicationDbContext db, IProfileImageService images)
    {
        var controller = new StudentsController(db, images, NullLogger<StudentsController>.Instance);
        controller.TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider());
        return controller;
    }

    private sealed class RecordingImageService : IProfileImageService
    {
        public ProfileImageSaveResult SaveResult { get; set; } = new(true, "/uploads/students/saved.png");
        public List<string?> Deleted { get; } = [];
        public Task<ProfileImageSaveResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default) => Task.FromResult(SaveResult);
        public Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default) { Deleted.Add(relativePath); return Task.CompletedTask; }
        public bool Exists(string? relativePath) => false;
    }

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        private Dictionary<string, object> _values = [];
        public IDictionary<string, object> LoadTempData(HttpContext context) => _values;
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) => _values = new(values);
    }

    private sealed class DbFixture : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        public ApplicationDbContext Db { get; }
        private DbFixture(SqliteConnection connection, ApplicationDbContext db) { _connection = connection; Db = db; }
        public static async Task<DbFixture> CreateAsync()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();
            var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options);
            await db.Database.EnsureCreatedAsync();
            db.Students.Add(new Student { FirstName = "Ескі", LastName = "Студент", Specialty = "Математика", Course = 1 });
            await db.SaveChangesAsync();
            return new(connection, db);
        }
        public async ValueTask DisposeAsync() { await Db.DisposeAsync(); await _connection.DisposeAsync(); }
    }
}
