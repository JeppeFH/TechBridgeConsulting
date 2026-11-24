using System;
using System.Collections.Generic;
using System.Text;

namespace Facade.DTO;

public class CreateServiceDto
{
    // brugeren skal ikke indtaste ID
    public string ServiceName { get; set; } = string.Empty;
    public decimal StandardHourlyRate { get; set; }
    public decimal StandardDuration { get; set; }
    public int ServiceNumber { get; set; }

}
