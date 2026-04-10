using System.ComponentModel.DataAnnotations;

public class EntrepreneurModuleModeDto
{
    [Required]
    public Guid entrepreneurId { get; set; }

    [Required]
    public Guid trainingSessionId { get; set; }

    [Required]
    public Guid trainingModeId { get; set; }
}

public class EntrepreneurTrainSessionDto
{
    [Required]
    [MinLength(1)]
    public List<EntrepreneurModuleModeDto> registrations { get; set; } = new();
}