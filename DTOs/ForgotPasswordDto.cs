using System.ComponentModel.DataAnnotations;
public class ForgotPasswordDto
{
    [Required(ErrorMessage = "L'email est obligatoire"), StringLength(250), EmailAddress]
    [Sanitize]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;
}
public class ResetPasswordDto
{
    [Required(ErrorMessage = "Le token est obligatoire"), StringLength(250), EmailAddress]
    public string Token { get; set; } = null!;

    [Required(ErrorMessage = "Le mot de passe est requis")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Le mot de passe doit contenir au moins une majuscule, une minuscule, un chiffre et un caractère spécial.")]
    public string NewPassword { get; set; } = null!;

    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le mot de passe")]
    [Compare("Password", ErrorMessage = "Le mot de passe et la confirmation ne correspondent pas")]
    public string ConfirmPassword { get; set; } = null!;
}