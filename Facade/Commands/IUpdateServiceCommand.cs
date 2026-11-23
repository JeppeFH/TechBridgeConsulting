using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO;

namespace Facade.Commands;

public interface IUpdateServiceCommand
{
    Task<Guid> ExecuteAsync(UpdateServiceDto dto);
}
