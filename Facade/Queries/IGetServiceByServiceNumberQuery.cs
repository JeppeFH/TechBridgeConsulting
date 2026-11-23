using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO;

namespace Facade.Queries;

public  interface IGetServiceByServiceNumberQuery
{
    
        Task<ShowServiceDto?> ExecuteAsync(int serviceNumber);
    

}
