using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Välj ett användarnamn.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Användarnamnet ska vara 3–20 tecken.")]
    [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Använd bara a–z, 0–9 och _.")]
    [Display(Name = "Användarnamn")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Välj ett lösenord.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Lösenordet ska vara minst 8 tecken.")]
    [DataType(DataType.Password)]
    [Display(Name = "Lösenord")]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Lösenorden är inte lika.")]
    [DataType(DataType.Password)]
    [Display(Name = "Upprepa lösenord")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Skriv ditt användarnamn.")]
    [Display(Name = "Användarnamn")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Skriv ditt lösenord.")]
    [DataType(DataType.Password)]
    [Display(Name = "Lösenord")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
