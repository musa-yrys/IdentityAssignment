using System.ComponentModel.DataAnnotations;

namespace IdentityAssignment.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Атыңызды енгізіңіз.")]
    [StringLength(60)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегіңізді енгізіңіз.")]
    [StringLength(60)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Электрондық поштаңызды енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді енгізіңіз.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Құпиясөз кемінде 8 таңбадан тұруы керек.")]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді растаңыз.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Құпиясөздер сәйкес емес.")]
    [Display(Name = "Құпиясөзді растау")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
