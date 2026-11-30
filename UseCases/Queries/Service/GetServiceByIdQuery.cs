using Domain;
using Facade.Queries.Service;
using Facade.DTO.Service;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Service;

public class GetServiceByIdQuery : IGetServiceByIdQuery
{
    private readonly IServiceRepository _serviceRepository;

    // Døren ind (Repository gives med via constructor injection).
    public GetServiceByIdQuery(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<ReadServiceDto?> ExecuteAsync(Guid serviceId)
    {
        ServiceEntity? service = await _serviceRepository.GetByIdAsync(serviceId);

        if (service is null)
        {
            return null;
        }

        return ServiceMapper.ToDto(service);
    }
}
