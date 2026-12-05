using System.ComponentModel.DataAnnotations;

namespace UniSpace.ViewModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Электрондық поштаны енгізіңіз.")]
    [EmailAddress]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпия сөзді енгізіңіз.")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпия сөз")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Мені есте сақтау")]
    public bool RememberMe { get; set; }
}

public sealed class RegisterViewModel
{
    [Required, EmailAddress]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Құпия сөз")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Құпия сөздер сәйкес емес.")]
    [Display(Name = "Құпия сөзді растау")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
