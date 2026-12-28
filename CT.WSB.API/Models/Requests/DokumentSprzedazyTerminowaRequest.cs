using Soneta.Types;

namespace CT.WSB.API.Models.Requests
{
    public class DokumentSprzedazyTerminowaRequest : DokumentSprzedazyRequest
    {
        public Date DataPlatnosci { get; set; }
    }
}
