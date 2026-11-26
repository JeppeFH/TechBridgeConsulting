using Facade.DTO.Service;

namespace Facade.Queries.Service;

public interface IGetServiceByIdQuery
{
    Task<ReadServiceDto?> ExecuteAsync(Guid serviceId);
}
