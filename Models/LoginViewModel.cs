using System.ComponentModel.DataAnnotations;

namespace IdentityAssignment.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Электрондық поштаңызды енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді енгізіңіз.")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Мені есте сақтау")]
    public bool RememberMe { get; set; }
}
