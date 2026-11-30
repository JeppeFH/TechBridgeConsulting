using Domain;

namespace Infrastructure.Interfaces;

public interface IServiceRepository
{
    Task<ServiceEntity?> GetByIdAsync(Guid serviceId);
    Task<List<ServiceEntity>> GetAllAsync();
    Task AddAsync(ServiceEntity service);
    Task UpdateAsync(ServiceEntity service);
}



