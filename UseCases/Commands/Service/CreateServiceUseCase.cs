using Domain;
using Facade.Commands.Service;
using Facade.DTO.Service;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Service;

public class CreateServiceUseCase : ICreateServiceUseCase
{
    private readonly IServiceRepository _serviceRepository;

    public CreateServiceUseCase(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateServiceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        ServiceEntity service = new ServiceEntity(
            dto.ServiceName,
            dto.StandardHourlyRate,
            dto.StandardDuration);

        await _serviceRepository.AddAsync(service);

        return service.ServiceId;
    }
}


