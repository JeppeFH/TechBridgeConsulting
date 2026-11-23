namespace Domain
{

    /* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
    med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */
    public class ServiceEntity2
    {
        public Guid Serviceid { get; private set; }
        public string Servicename { get; private set; } 
        public decimal StandardHourlyRate { get; private set; }
        public decimal StandardDuration { get; private set; }
        public int ServiceNumber { get; private set; } 


        //Soft delete/deaktiver metode som erstatning for DeleteAsync til at undgå fejl i databasen - ikke et must have.
        // public bool IsActive { get; private set; } = true;

        private ServiceEntity2()
        {
            // Parameterless constructor for EF Core
        }

        public ServiceEntity2(Guid serviceid, string servicename, decimal standardHourlyRate, decimal standardDuration, int serviceNumber)
        {
            if (serviceid == Guid.Empty)
            {
                throw new ArgumentException("ServiceId må ikke være tom.", nameof(serviceid));
            }

            if (string.IsNullOrWhiteSpace(servicename) )
            {
                throw new ArgumentException("Servicenavn må ikke være tomt eller kun indeholde mellemrum.", nameof(servicename));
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
           

            Serviceid = serviceid; // NewGuid bliver lavet i AddServiceUseCase.cs
            Servicename = servicename;
            StandardHourlyRate = standardHourlyRate;
            StandardDuration = standardDuration;
            ServiceNumber = serviceNumber;


        }

      
       

        public void EditService (string newServicenavn, decimal newStandardHourlyRate, decimal newStandardDuration, int newServiceNumber)
        {
                if (string.IsNullOrWhiteSpace(newServicenavn))
                {
                    throw new ArgumentException("Servicenavn må ikke være tomt eller kun indeholde mellemrum.", nameof(newServicenavn));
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

                Servicename = newServicenavn;   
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
