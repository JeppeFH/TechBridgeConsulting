using Infrastructure;
using Domain;
using Facade.Commands;
using Facade;
using Facade.DTO;
using Infrastructure.Interfaces;
using Facade.Commands;
using Facade.Queries;

namespace UseCases
{
    public class AddServiceUseCase : IAddServiceCommand


    //værktøjskassen
    {
        private readonly IServiceRepository _serviceRepository;


        //døren ind
        public AddServiceUseCase(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }


        //3 trins raketten
        public async Task<Guid> ExecuteAsync(CreateServiceDto dto)
        {
            // trin 1: materialiser (hent entiteten frem)
            var newId = Guid.NewGuid();


            // trin 2: forretningslogik (kald entitetens metode)
            var newService = new ServiceEntity(newId, dto.ServiceName, dto.StandardHourlyRate, dto.StandardDuration, dto.ServiceNumber);


            // trin 3: persister (gem ændringen i databasen)
            await _serviceRepository.AddAsync(newService);

            return newId;
        }
    }
}
