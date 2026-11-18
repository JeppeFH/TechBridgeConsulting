namespace Domain.Entities2
{
    public class Ydelse
    {
        public Guid Ydelsesid { get; private set; }
        public string Ydelsesnavn { get; private set; }
        public decimal StandardTimepris { get; private set; }
        public decimal StandardVarighed { get; private set; }

        private Ydelse()
        {
            // Parameterless constructor for EF Core
        }

        public Ydelse(Guid ydelsesid, string ydelsesnavn, decimal standardTimepris, decimal standardVarighed)
        {
            if (string.IsNullOrWhiteSpace(ydelsesnavn))
            {
                throw new ArgumentException("Ydelsesnavn må ikke være tomt eller kun indeholde mellemrum.", nameof(ydelsesnavn));
            }

            if (standardTimepris <= 0)
            {
                throw new ArgumentException("StandardTimepris må ikke være negativ.", nameof(standardTimepris));
            }

            if (standardVarighed <= 0)
            {
                throw new ArgumentException("StandardVarighed må ikke være negativ.", nameof(standardVarighed));
            }

            Ydelsesid = ydelsesid;
            Ydelsesnavn = ydelsesnavn;
            StandardTimepris = standardTimepris;
            StandardVarighed = standardVarighed;
        }

       
       

        public void RedigerYdelse(string nytYdelsesnavn, decimal nytStandardTimepris, decimal nytStandardVarighed)
        {
                if (string.IsNullOrWhiteSpace(nytYdelsesnavn))
                {
                    throw new ArgumentException("Ydelsesnavn må ikke være tomt eller kun indeholde mellemrum.", nameof(nytYdelsesnavn));
                }

                if (nytStandardTimepris <= 0)
                {
                throw new ArgumentException("Standard time prisen skal være større end 0", nameof(nytStandardTimepris)); 
                }
                
                if (nytStandardVarighed <= 0)
                {
                throw new ArgumentException("standard varigheden skal være over 0", nameof(nytStandardVarighed));
                }

                Ydelsesnavn = nytYdelsesnavn;   
                StandardTimepris = nytStandardTimepris;
                StandardVarighed = nytStandardVarighed;



        }
    }

}
