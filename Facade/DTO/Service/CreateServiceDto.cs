namespace Facade.DTO.Service;

public class CreateServiceDto
{
    public string ServiceName { get; set; } = string.Empty;
    public decimal StandardHourlyRate { get; set; }
    public decimal StandardDuration { get; set; }
}
