using Domain;
using Facade.DTO.Service;
using Facade.Queries.Service;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Service;

public class GetAllServicesQuery : IGetAllServicesQuery
{
    private readonly IServiceRepository _serviceRepository;

    public GetAllServicesQuery(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<List<ReadServiceDto>> ExecuteAsync()
    {
        List<ServiceEntity> services = await _serviceRepository.GetAllAsync();

        return services.Select(ServiceMapper.ToDto).ToList();
    }
}
