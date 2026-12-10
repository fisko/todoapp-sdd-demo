using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Emaili është i detyrueshëm")]
    [EmailAddress(ErrorMessage = "Emaili nuk është i vlefshëm")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm")]
    [MinLength(8, ErrorMessage = "Fjalëkalimi duhet të ketë të paktën 8 karaktere")]
    [DataType(DataType.Password)]
    [Display(Name = "Fjalëkalimi")]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Fjalëkalimet nuk përputhen")]
    [DataType(DataType.Password)]
    [Display(Name = "Përsërite fjalëkalimin")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Emaili është i detyrueshëm")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm")]
    [DataType(DataType.Password)]
    [Display(Name = "Fjalëkalimi")]
    public string Password { get; set; } = "";
}
