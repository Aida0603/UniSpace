using System.ComponentModel.DataAnnotations;

namespace UniSpace.Models;

public sealed class Student
{
    public int Id { get; set; }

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

    [StringLength(260)]
    public string? ProfileImagePath { get; set; }
}
