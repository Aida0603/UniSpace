using UniSpace.Models;

namespace UniSpace.ViewModels;

public sealed class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string? SearchString { get; init; }
    public int CurrentPage { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    public int FirstItem => TotalCount == 0 ? 0 : ((CurrentPage - 1) * PageSize) + 1;
    public int LastItem => Math.Min(CurrentPage * PageSize, TotalCount);
}
