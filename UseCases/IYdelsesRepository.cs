using System;
using System.Collections.Generic;
using System.Text;
using Domain;


/* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser med
timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */

/* use case(opskriften):  */

/* hvilke ingredienser mangler?(interface = indkøbsliste): 
 * hvad skal denne handling gøre?: den skal hente en ydelse, ændre dens data og gemme den.
 * 
*/


namespace UseCases
{
    public interface IYdelsesRepository
    {
        // Hent en enkelt entitet ud fra dens ID
        Task<Ydelse?> GetByIdAsync(Guid id);


        // Hent alle entiteter
        Task<List<Ydelse>> GetAllAsync();


        // Tilføj en ny entitet
        Task AddAsync(Ydelse ydelse);


        //Gem ændringer i databasen
        Task SaveChangesAsync();

    }
}



