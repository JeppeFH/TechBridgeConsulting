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
 
- der skal kunne oprettes/hentes en ydelse,
- der skal kunne redigeres en ydelse,
- ydelsen skal kunne gemmes i databasen.

- skal kunne slettes en ydelse er ikke et must have.
- se alle ydelser er ikke et must have. */



namespace Infrastructure.Interfaces
{
    public interface IServiceRepository
    {
        // Hent en enkelt ydelsesentitet ud fra dens ID
        Task<ServiceEntity?> GetByIdAsync(Guid serviceId);


        // Hent alle ydelsesentiteter - ikke must have
        // Task<List<ServiceEntity>> GetAllAsync();


        // Tilføj en ny ydelsesentitet
        Task AddAsync(ServiceEntity service);


        //Gem ændringer i databasen
        Task UpdateAsync(ServiceEntity service);


        // Hent Serviceentitet med servicenummer
        Task<ServiceEntity?> GetByServiceNumberAsync(int serviceNumber);



        // Rediger/updateAsync erstattes af redigermetode i ydelsesentiteten for at undgå public set. 



        // mulighed for deleteAsync erstattes af soft delete/deaktiver metode i serviceentiteten og dertilhørende usecase for at undgå fejl i databasen, men ikke et must have.
    }
}



