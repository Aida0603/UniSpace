using UniSpace.Models;

namespace UniSpace.ViewModels;

public sealed class DashboardViewModel
{
    public int StudentCount { get; init; }
    public int SpecialtyCount { get; init; }
    public int WithAvatarCount { get; init; }
    public int WithoutAvatarCount => StudentCount - WithAvatarCount;
    public IReadOnlyList<Student> RecentStudents { get; init; } = [];
}
