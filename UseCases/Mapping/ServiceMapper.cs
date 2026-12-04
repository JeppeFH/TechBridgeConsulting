using Domain;
using Facade.DTO.Service;

namespace UseCases.Mapping;

internal static class ServiceMapper
{
    public static ReadServiceDto ToDto(ServiceEntity service)
    {
        return new ReadServiceDto
        { 
            ServiceId = service.ServiceId,
            ServiceNumber = service.ServiceNumber,
            ServiceName = service.ServiceName,
            StandardHourlyRate = service.StandardHourlyRate,
            StandardDuration = service.StandardDuration
        };
    }
}
