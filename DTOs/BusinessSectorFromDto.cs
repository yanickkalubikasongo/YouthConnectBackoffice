using System.ComponentModel.DataAnnotations;
using EquityYouthApp.Services;

namespace EquityYouthApp.DTOs
{
    public class BusinessSectorFromDto
    {
        [Required(ErrorMessage = "Sector name is required")] // obligatoire
        [Sanitize] // nettoyage automatique des espaces et vérification d'au moins une lettre
        [StringLength(15, ErrorMessage = "Sector name cannot exceed 15 characters")] // longueur max
        [Display(Name = "Sector Name")] // nom lisible dans les messages
        public string sectorName { get; set; } = null!;
    }
}