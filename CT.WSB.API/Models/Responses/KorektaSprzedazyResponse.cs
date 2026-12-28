using System.Collections.Generic;

namespace CT.WSB.API.Models.Responses
{
    public class KorektaSprzedazyResponse
    {
        public int ID { get; set; }
        public string NumerDokumentu { get; set; }
        public List<PozycjaResponse> Pozycje { get; set; }
    }
}
