using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class BlacklistedToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Token { get; set; } = null!;

        [Required]
        public bool IsLogout { get; set; } = false;

        [Required]
        public DateTime ExpireAt { get; set; }
    }
}