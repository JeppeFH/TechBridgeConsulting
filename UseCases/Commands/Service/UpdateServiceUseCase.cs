using Domain;
using Facade.Commands.Service;
using Facade.DTO.Service;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Service;

/*User story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */

public class UpdateServiceUseCase : IUpdateServiceUseCase
{
    private readonly IServiceRepository _serviceRepository;

    public UpdateServiceUseCase(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task ExecuteAsync(UpdateServiceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        // materialiser (hent ydelsen frem)
        ServiceEntity? service = await _serviceRepository.GetByIdAsync(dto.ServiceId);

        if (service is null)
        {
            throw new InvalidOperationException("Ydelsen findes ikke.");
        }

        // forretningslogik (ændringen og valideringen sker i domænet)
        service.EditService(dto.ServiceName, dto.StandardHourlyRate, dto.StandardDuration);

        // Persister (gem ændringen i databasen)
        await _serviceRepository.UpdateAsync(service);
    }

}
