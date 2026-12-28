using Soneta.Types;
using System.Collections.Generic;

namespace CT.WSB.API.Models.Requests
{
    public class DokumentSprzedazyRequest
    {
        public string NIPKontrahenta { get; set; }
        public string NazwaKontrahenta { get; set; }
        public string Miejscowosc { get; set; }
        public string Ulica { get; set; }
        public string NrDomu { get; set; }
        public string Lokal { get; set; }
        public string KodPocztowy { get; set; }
        public string KodKraju { get; set; }
        public string NietypowaLokalizacja { get; set; }
        public AdresOdbiorcyRequest AdresOdbiorcy { get; set; }

        public string SposobZaplaty { get; set; }
        public string NrObcy { get; set; }
        public string Opis { get; set; }
        public Date Data { get; set; }
        public Date DataSprzedazy { get; set; }
        public string email { get; set; }
        public List<PozycjaRequest> Pozycje { get; set; }
    }
}
