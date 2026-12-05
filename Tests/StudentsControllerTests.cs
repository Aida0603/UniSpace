using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using UniSpace.Controllers;
using UniSpace.Data;
using UniSpace.Models;
using UniSpace.Services;
using UniSpace.ViewModels;

namespace UniSpace.Tests;

public sealed class StudentsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;

    public StudentsControllerTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        _db.Database.EnsureCreated();
        _db.Students.AddRange(Enumerable.Range(1, 13).Select(i => new Student
        {
            FirstName = i == 1 ? "Айару" : $"Аты{i}",
            LastName = i == 2 ? "Омаров" : $"Тегі{i}",
            Specialty = i <= 7 ? "Ақпараттық технологиялар" : "Математика",
            Course = 1, GroupName = "T-1"
        }));
        _db.SaveChanges();
    }

    [Fact] public async Task T01_SearchesByFirstName() => Assert.Single((await GetModel("Айару")).Students);
    [Fact] public async Task T02_SearchesByLastName() => Assert.Single((await GetModel("Омаров")).Students);
    [Fact] public async Task T03_SearchesBySpecialty() { var m = await GetModel("Математика"); Assert.Equal(5, m.Students.Count); Assert.Equal(6, m.TotalCount); }
    [Fact] public async Task T04_BlankSearchReturnsAll() => Assert.Equal(13, (await GetModel(" ")).TotalCount);
    [Fact] public async Task T05_SearchTrimsWhitespace() { var m = await GetModel("  Айару  "); Assert.Equal("Айару", m.SearchString); Assert.Single(m.Students); }
    [Fact] public async Task T06_NoResultsIsHandled() { var m = await GetModel("Жоқ"); Assert.Empty(m.Students); Assert.Equal(0, m.TotalPages); }
    [Fact] public async Task T07_PageContainsAtMostFive() => Assert.Equal(5, (await GetModel()).Students.Count);
    [Fact] public async Task T08_SecondAndThirdPagesWork() { Assert.Equal(5, (await GetModel(page: 2)).Students.Count); Assert.Equal(3, (await GetModel(page: 3)).Students.Count); }
    [Fact] public async Task T09_SearchIsPreservedAcrossPages() { var m = await GetModel("Ақпараттық", 2); Assert.Equal("Ақпараттық", m.SearchString); Assert.Equal(2, m.CurrentPage); Assert.Equal(2, m.Students.Count); }
    [Theory, InlineData(-4), InlineData(0)] public async Task T10_T11_NonPositivePageBecomesOne(int page) => Assert.Equal(1, (await GetModel(page: page)).CurrentPage);
    [Fact] public async Task T12_ExcessivePageBecomesLastPage() => Assert.Equal(3, (await GetModel(page: 999)).CurrentPage);
    [Fact] public void T26_MutationsRequireAdminRole()
    {
        foreach (var name in new[] { "Create", "Edit", "Delete" })
        {
            var methods = typeof(StudentsController).GetMethods().Where(m => m.Name == name);
            Assert.All(methods, m => Assert.Contains(m.GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>(), a => a.Roles == "Admin"));
        }
    }

    private async Task<StudentListViewModel> GetModel(string? search = null, int page = 1)
    {
        var controller = new StudentsController(_db, new StubImageService(), NullLogger<StudentsController>.Instance);
        var result = Assert.IsType<ViewResult>(await controller.Index(search, page));
        return Assert.IsType<StudentListViewModel>(result.Model);
    }

    public void Dispose() { _db.Dispose(); _connection.Dispose(); }

    private sealed class StubImageService : IProfileImageService
    {
        public Task<ProfileImageSaveResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default) => Task.FromResult(new ProfileImageSaveResult(true, "/uploads/students/x.png"));
        public Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public bool Exists(string? relativePath) => false;
    }
}
