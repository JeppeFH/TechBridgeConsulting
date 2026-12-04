using Domain;

namespace Infrastructure.Interfaces;

/* Hver metode gemmer deres egne ændringer (MADR-0003, en DbContext pr. operation) */
public interface ICustomerRepository
{
    Task<CustomerEntity?> GetById(Guid customerId);
    Task<List<CustomerEntity>> GetAll();
    Task Add(CustomerEntity customer);
    Task Update(CustomerEntity customer);
}
