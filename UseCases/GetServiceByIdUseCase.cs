using System;
using System.Collections.Generic;
using System.Text;
using Facade;
using Facade.DTO;
using Facade.Queries;
using Domain;
using Infrastructure;
using Infrastructure.Interfaces;

namespace UseCases;


//Querry usecase
public class GetServiceByIdUseCase : IGetServiceByIdQuery
{
    //værktøjskassen
    private readonly IServiceRepository _serviceRepository;


    // Døren ind
    public GetServiceByIdUseCase(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    // 3 trinsraket
    public async Task<ShowServiceDto?> ExecuteAsync(Guid serviceId)
    {
        //hent entitet
        var serviceEntity = await _serviceRepository.GetByIdAsync(serviceId);

        //metode
        if (serviceEntity is null)
        {
            return null;
        }

        // returner
        return new ShowServiceDto
        {
            ServiceId = serviceEntity.ServiceId,
            ServiceName = serviceEntity.ServiceName,
            StandardHourlyRate = serviceEntity.StandardHourlyRate,
            StandardDuration = serviceEntity.StandardDuration,
            ServiceNumber = serviceEntity.ServiceNumber
        };
    }
}
