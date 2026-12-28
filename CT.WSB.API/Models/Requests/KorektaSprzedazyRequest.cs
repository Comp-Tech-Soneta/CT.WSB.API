using System.Collections.Generic;

namespace CT.WSB.API.Models.Requests
{
    public class KorektaSprzedazyRequest
    {
        public string NrObcy { get; set; }
        public List<PozycjaRequest> Pozycje { get; set; }
    }
}
