using System;
using System.Collections.Generic;
using System.Text;

namespace Facade.DTO;

public class UpdateServiceDto
{
    public Guid Serviceid { get; set; }
    public string Servicename { get; set; }
    public decimal StandardHourlyRate { get; set; }
    public decimal StandardDuration { get; set; }
    public int ServiceNumber { get; set; }

}
