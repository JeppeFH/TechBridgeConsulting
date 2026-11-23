using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO;

namespace Facade.Queries;

public interface IGetServiceByIdQuery
{
    Task<ShowServiceDto?> ExecuteAsync(Guid serviceId);
}
