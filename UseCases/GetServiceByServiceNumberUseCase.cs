using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO;
using Facade.Queries;
using Infrastructure.Interfaces;

namespace UseCases;

// querry usecase
public class GetServiceByServiceNumberUseCase : IGetServiceByServiceNumberQuery
{

    //Querry usecase
   
    
        //værktøjskassen
        private readonly IServiceRepository _serviceRepository;


        // Døren ind
        public GetServiceByServiceNumberUseCase(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        // 3 trinsraket
        public async Task<ShowServiceDto?> ExecuteAsync(int ServiceNumber)
        {
            //hent entitet
            var serviceEntity = await _serviceRepository.GetByServiceNumberAsync(ServiceNumber);

            //metode
            if (serviceEntity is null)
            {
                throw new ArgumentException("entiteten er tom");

                //mulighed - vis liste med alle servicenumre og deres entitteter?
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
