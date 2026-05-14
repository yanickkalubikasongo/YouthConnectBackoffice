using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class IpLoginAttempt
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IpLoginAttemptId { get; set; }

    [Required]
    public string IpAddress { get; set; } = null!;

    [Required]
    public DateTime AttemptAt { get; set; }
}