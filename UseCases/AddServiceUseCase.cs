using Infrastructure.Interfaces2;
using Infrastructure;
using Domain;


namespace UseCases
{
    public class AddServiceUseCase


    //værktøjskassen
    {
        private readonly IServiceRepository _serviceRepository;


        //døren ind
        public AddServiceUseCase(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }


        //3 trins raketten
        public async Task<Guid> ExecuteAsync(string servicename, decimal standardHourlyRate, decimal standardDuration, int serviceNumber)
        {
            // trin 1: materialiser (hent entiteten frem)
            var newId = Guid.NewGuid();


            // trin 2: forretningslogik (kald entitetens metode)
            var newService = new ServiceEntity2(newId, servicename, standardHourlyRate, standardDuration, serviceNumber);


            // trin 3: persister (gem ændringen i databasen)
            await _serviceRepository.AddAsync(newService);

            await _serviceRepository.SaveChangesAsync();

            return newId;
        }
    }
}
