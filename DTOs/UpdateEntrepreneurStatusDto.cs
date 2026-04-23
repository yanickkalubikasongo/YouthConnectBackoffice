namespace EquityYouthApp.DTOs
{
    public class UpdateEntrepreneurStatusDto
    {
        public List<Guid> EntrepreneurIds { get; set; } = new();
        public Guid Action { get; set; }
    }
}