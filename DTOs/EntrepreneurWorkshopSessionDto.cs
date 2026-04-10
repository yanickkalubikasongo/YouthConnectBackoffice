using System.ComponentModel.DataAnnotations;

public class EntrepreneurWorkshopModeDto
{
    [Required]
    public Guid entrepreneurId { get; set; } 

    [Required]
    public Guid workshopSessionId { get; set; } 

    [Required]
    public Guid workshopModeId { get; set; } 
}

public class EntrepreneurWorkshopSessionDto
{
    [Required]
    [MinLength(1)]
    public List<EntrepreneurWorkshopModeDto> registrations { get; set; } = new();
}