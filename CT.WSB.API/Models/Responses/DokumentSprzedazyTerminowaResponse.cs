using Soneta.Types;
using System.Collections.Generic;

namespace CT.WSB.API.Models.Responses
{
    public class DokumentSprzedazyTerminowaResponse : DokumentSprzedazyResponse
    {
        public List<Date> TerminyPlatnosci { get; set; }
    }
}
