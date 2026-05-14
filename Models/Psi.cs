using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EquityYouthApp.Models;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Email), IsUnique = true)]
public class Psi
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PsiId { get; set; }

    [Required]
    public string PsiName { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;

    [Required] [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$", ErrorMessage = "Le mot de passe doit contenir au moins une majuscule, une minuscule, un chiffre et un caractère spécial.")]
    public string Password { get; set; } = null!;

    [Required]
    public bool IsPasswordActive { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ? UpdatedAt { get; set; } = null;

    public int FailedLoginAttempts { get; set; } = 0;

    // Date et heure jusqu’à laquelle l’utilisateur est verrouillé
    public DateTime? LockoutEnd { get; set; }
    public string PasswordResetToken { get; set; } = string.Empty;
    public DateTime? PasswordResetTokenExpireAt { get; set; }
    public ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();
    public ICollection<Entrepreneur> ? Entrepreneurs { get; set; } = new List<Entrepreneur>();
}