using System;
using System.Collections.Generic;
using System.Text;
using Domain;

/* interface */

/* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser med
timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */

/* acceptkriterier:
- ydelse har unikt id.
- Standardtimeprisen er større end 0, og gemmes som decimal.
- Standardvarigheden er 7,5 timer i minimumsløsningen. */

/* hvilke handlinger er der brug for? 
 
- der skal kunne oprettes en ydelse,
- der skal kunne redigeres en ydelse,
- den skal hente en ydelse,
- ydelsen skal kunne gemmes i databasen.
- der skal kunne slettes en ydelse.
- man skal kunne se alle ydelser
*/




namespace UseCases
{
    public interface IServiceRepository
    {
        // Hent en enkelt ydelsesentitet ud fra dens ID
        Task<Service?> GetByIdAsync(Guid id);


        // Hent alle ydelsesentiteter
        Task<List<Service>> GetAllAsync();


        // Tilføj en ny ydelsesentitet
        Task AddAsync(Service service);


        //Gem ændringer i databasen
        Task SaveChangesAsync();



        // Rediger/updateAsync erstattes af redigermetode i ydelsesentiteten for at undgå public set. 
        


        // deleteAsync erstattes af soft delete/deaktiver metode i serviceentiteten og dertilhørende usecase for at undgå fejl i databasen.
    }
}



