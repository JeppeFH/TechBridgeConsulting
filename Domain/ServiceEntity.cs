namespace Domain
{

    /* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
    med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */
    public class ServiceEntity
    {
        public Guid ServiceId { get; private set; }
        public string ServiceName { get; private set; } = string.Empty;
        public decimal StandardHourlyRate { get; private set; }
        public decimal StandardDuration { get; private set; }
        public int ServiceNumber { get; private set; } 


        //Soft delete/deaktiver metode som erstatning for DeleteAsync til at undgå fejl i databasen - ikke et must have.
        // public bool IsActive { get; private set; } = true;

        private ServiceEntity()
        {
            // Parameterless constructor for EF Core
        }

        public ServiceEntity(Guid serviceId, string serviceName, decimal standardHourlyRate, decimal standardDuration, int serviceNumber)
        {
            if (serviceId == Guid.Empty)
            {
                throw new ArgumentException("ServiceId må ikke være tom.", nameof(serviceId));
            }

            if (string.IsNullOrWhiteSpace(serviceName) )
            {
                throw new ArgumentException("Servicenavn må ikke være tomt eller kun indeholde mellemrum.", nameof(serviceName));
            }

            if (standardHourlyRate <= 0 )
            {
                throw new ArgumentException("StandardHourlyRate skal være over nul.", nameof(standardHourlyRate));
            }

            if (standardDuration <= 0)
            {
                throw new ArgumentException("StandardDuration skal være over nul.", nameof(standardDuration));
            }
            if (serviceNumber <= 0)
            {
                throw new ArgumentException("ServiceNumber skal være over nul.", nameof(serviceNumber));
            }
           

            ServiceId = serviceId; // NewGuid bliver lavet i AddServiceUseCase.cs
            ServiceName = serviceName;
            StandardHourlyRate = standardHourlyRate;
            StandardDuration = standardDuration;
            ServiceNumber = serviceNumber;


        }

      
       

        public void EditService (string newServiceNavn, decimal newStandardHourlyRate, decimal newStandardDuration, int newServiceNumber)
        {
                if (string.IsNullOrWhiteSpace(newServiceNavn))
                {
                    throw new ArgumentException("Servicenavn må ikke være tomt eller kun indeholde mellemrum.", nameof(newServiceNavn));
                }

                if (newStandardHourlyRate <= 0)
                {
                throw new ArgumentException("Standard hourly rate skal være større end 0", nameof(newStandardHourlyRate)); 
                }
                
                if (newStandardDuration <= 0)
                {
                throw new ArgumentException("standard duration skal være over 0", nameof(newStandardDuration));
                }
                if (newServiceNumber <= 0)
                {
                    throw new ArgumentException("ServiceNumber skal være over 0", nameof(newServiceNumber));
                }

                ServiceName = newServiceNavn;   
                StandardHourlyRate = newStandardHourlyRate;
                StandardDuration = newStandardDuration;
                ServiceNumber = newServiceNumber;
        }

       /* delete/deaktiver metode - ikke et must have.
        * public void DeactivateService()
        {
            IsActive = false;
        } */

    }

}
