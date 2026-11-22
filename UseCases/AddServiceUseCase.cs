using UseCases.Interfaces;
using Domain;


namespace UseCases
{
    public class AddServiceUseCase
    {
        private readonly IServiceRepository _serviceRepository;

        public AddServiceUseCase(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<Guid> ExecuteAsync(string servicename, decimal standardHourlyRate, decimal standardDuration)
        {
            var newId = Guid.NewGuid();

            var newService = new ServiceEntity2(newId, servicename, standardHourlyRate, standardDuration);
            
            await _serviceRepository.AddAsync(newService);

            await _serviceRepository.SaveChangesAsync();

            return newId;
        }
    }
}
