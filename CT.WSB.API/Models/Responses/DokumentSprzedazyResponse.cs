using CT.WSB.API.Models.Requests;
using System.Collections.Generic;

namespace CT.WSB.API.Models.Responses
{
    public class DokumentSprzedazyResponse : DokumentSprzedazyRequest
    {
        public int ID { get; set; }
        public string NumerDokumentu { get; set; }
        public new List<PozycjaResponse> Pozycje { get; set; }
    }
}
