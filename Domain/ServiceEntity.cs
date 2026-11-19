namespace Domain
{

    /* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
    med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */
    public class ServiceEntity
    {
        public Guid Serviceid { get; private set; }
        public string Servicename { get; private set; }
        public decimal StandardHourlyRate { get; private set; }
        public decimal StandardDuration { get; private set; }


        //Soft delete/deaktiver metode som erstatning for DeleteAsync til at undgå fejl i databasen - ikke et must have.
        // public bool IsActive { get; private set; } = true;

        private ServiceEntity()
        {
            // Parameterless constructor for EF Core
        }

        public ServiceEntity(Guid serviceid, string servicename, decimal standardHourlyRate, decimal standardDuration)
        {
            if (string.IsNullOrWhiteSpace(servicename))
            {
                throw new ArgumentException("Servicenavn må ikke være tomt eller kun indeholde mellemrum.", nameof(servicename));
            }

            if (standardHourlyRate <= 0)
            {
                throw new ArgumentException("StandardHourlyRate må ikke være negativ.", nameof(standardHourlyRate));
            }

            if (standardDuration <= 0)
            {
                throw new ArgumentException("StandardDuration må ikke være negativ.", nameof(standardDuration));
            }

            Serviceid = serviceid;
            Servicename = servicename;
            StandardHourlyRate = standardHourlyRate;
            StandardDuration = standardDuration;
        }

       
       

        public void EditService (string newServicenavn, decimal newStandardHourlyRate, decimal newStandardDuration)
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

                Servicename = newServicenavn;   
                StandardHourlyRate = newStandardHourlyRate;
                StandardDuration = newStandardDuration;
        }

       /* delete/deaktiver metode - ikke et must have.
        * public void DeactivateService()
        {
            IsActive = false;
        } */

    }

}
