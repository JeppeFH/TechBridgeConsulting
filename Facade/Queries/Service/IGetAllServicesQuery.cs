using Facade.DTO.Service;

namespace Facade.Queries.Service;

public interface IGetAllServicesQuery
{
    Task<List<ReadServiceDto>> ExecuteAsync();
}
