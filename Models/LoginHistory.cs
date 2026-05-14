using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class LoginHistory
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int LoginHistoryId { get; set; }

    [Required]
    public int PsiId { get; set; }

    [ForeignKey(nameof(PsiId))]
    [JsonIgnore]
    public Psi Psi { get; set; } = null!;

    [Required]
    public DateTime LoginAt { get; set; } = DateTime.UtcNow;

    public string? IpAddress { get; set; } 
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; }  = DateTime.UtcNow;
}