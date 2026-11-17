namespace Domain
{
    public class Ydelse
    {
        public Guid Ydelsesid { get; private set; }
        public string Ydelsesnavn { get; private set; }
        public decimal StandardTimepris { get; private set; }
        public decimal StandardVarighed { get; private set; }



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

        public void RedigerYdelse(string ydelsesnavn, decimal standardTimepris, decimal standardVarighed)
        {
            if ( )
            {
                
            }
        }
    }
}
