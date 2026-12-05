using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace UniSpace.ViewModels;

public class CreateStudentViewModel
{
    [Required(ErrorMessage = "Атын енгізіңіз.")]
    [StringLength(50)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегін енгізіңіз.")]
    [StringLength(50)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығын енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Курс 1 мен 6 аралығында болуы керек.")]
    [Display(Name = "Курс")]
    public int Course { get; set; } = 1;

    [StringLength(20)]
    [Display(Name = "Топ")]
    public string? GroupName { get; set; }

    [Display(Name = "Аватар")]
    public IFormFile? ProfileImage { get; set; }
}

public sealed class EditStudentViewModel : CreateStudentViewModel
{
    public int Id { get; set; }
    public string? ExistingProfileImagePath { get; set; }
}
