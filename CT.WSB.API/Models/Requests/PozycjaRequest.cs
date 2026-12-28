using System.Collections.Generic;

namespace CT.WSB.API.Models.Requests
{
    public class PozycjaRequest
    {
        public int? Lp { get; set; }
        public string KodTowaru { get; set; }
        public string NazwaTowaru { get; set; }
        public decimal Ilosc { get; set; }
        public double CenaBrutto { get; set; }
        public string KodStawkiVAT { get; set; }
        public List<OpisAnalitycznyRequest> OpisyAnalityczne { get; set; }
    }
}
