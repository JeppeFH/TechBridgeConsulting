using System;
using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using Domain;
using Infrastructure;
using Facade.DTO;
using Facade;
using Facade.Commands;
using Infrastructure.Interfaces;

namespace UseCases;

/*User story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */


public class UpdateServiceUseCase : IUpdateServiceCommand
{
    //værktøjskassen (constructor injection) hvilket repository skal jeg snakke med?
    private readonly IServiceRepository _ServiceRepository;

    //Døren ind (Execute-metoden) "hvilke data kommer ind fra skærmen?" (f.eks. DTO)
    public UpdateServiceUseCase(IServiceRepository iServiceRepository)
    {
        _ServiceRepository = iServiceRepository;
    }

    //3-trins-raketten (selve arbejdet)
    public async Task<Guid> ExecuteAsync(UpdateServiceDto dto)
    {
        //trin 1: materialiser (hent entiteten frem)
        var serviceEntity = await _ServiceRepository.GetByIdAsync(dto.ServiceId);

        //trin 2: forretningslogik (kald entitetens metode)
        if (serviceEntity is null)
        {
            throw new ArgumentException("ServiceEntiteten har ikke nogle data");
        }
        serviceEntity.EditService(dto.ServiceName, dto.StandardHourlyRate, dto.StandardDuration, dto.ServiceNumber);

        //trin 3: persister (gem ændringen i databasen)
        await _ServiceRepository.UpdateAsync(serviceEntity);

        return dto.ServiceId;
    }

}
