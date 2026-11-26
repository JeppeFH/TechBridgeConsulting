namespace Facade.DTO.Service;

public class ReadServiceDto
{
    public Guid ServiceId { get; set; }
    public int ServiceNumber { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal StandardHourlyRate { get; set; }
    public decimal StandardDuration { get; set; }
}
