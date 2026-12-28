using Soneta.Core.Enums;

namespace CT.WSB.API.Models.Requests
{
    public class AdresOdbiorcyRequest
    {
        public string NazwaOdbiorcy { get; set; }
        public string NIPOdbiorcy { get; set; }
        public string Miejscowosc { get; set; }
        public string Ulica { get; set; }
        public string NrDomu { get; set; }
        public string Lokal { get; set; }
        public string KodPocztowy { get; set; }
        public string KodKraju { get; set; }
        public string NietypowaLokalizacja { get; set; }
        public RolaPodmiotuTrzeciegoKSeF TypOdbiorcyKSEF { get; set; }
#nullable enable
        public string? IdWewnKSEF { get; set; }
#nullable disable
    }
}
