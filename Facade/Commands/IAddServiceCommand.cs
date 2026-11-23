using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO;

namespace Facade.Commands;

public interface IAddServiceCommand
{
    Task<Guid> ExecuteAsync(CreateServiceDto dto);
}
