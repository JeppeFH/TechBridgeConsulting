using Infrastructure.Interfaces2;
using Infrastructure;
using Domain;
using Facade.Commands;
using Facade;
using Facade.DTO;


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
            var newService = new ServiceEntity2(newId, dto.Servicename, dto.StandardHourlyRate, dto.StandardDuration, dto.ServiceNumber);


            // trin 3: persister (gem ændringen i databasen)
            await _serviceRepository.AddAsync(newService);

            await _serviceRepository.SaveChangesAsync();

            return newId;
        }
    }
}
