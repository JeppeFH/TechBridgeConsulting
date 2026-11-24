using System;
using System.Collections.Generic;
using System.Text;

namespace Facade.DTO;

public class ShowServiceDto
{
    public Guid ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal StandardHourlyRate { get; set; }
    public decimal StandardDuration { get; set; }
    public int ServiceNumber { get; set; }

}
