using System;
using System.Collections.Generic;
using System.Text;
using Facade;
using Facade.DTO;
using Facade.Queries;
using Domain;
using Infrastructure.Interfaces2;
using Infrastructure;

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
    public async Task<ShowServiceDto?> ExecuteAsync(Guid serviceid)
    {
        //hent entitet
        var ServiceEntity = await _serviceRepository.GetByIdAsync(serviceid);

        //metode
        if (ServiceEntity is null)
        {
            return null;
        }

        // returner
        return new ShowServiceDto
        {
            Serviceid = ServiceEntity.Serviceid,
            Servicename = ServiceEntity.Servicename,
            StandardHourlyRate = ServiceEntity.StandardHourlyRate,
            StandardDuration = ServiceEntity.StandardDuration,
            ServiceNumber = ServiceEntity.ServiceNumber
        };
    }
}
