using Soneta.Types;

namespace CT.WSB.API.Models.Requests
{
    public class OpisAnalitycznyRequest
    {
        public string Wymiar { get; set; }
        public string Symbol { get; set; }
        public decimal Kwota { get; set; }
        public decimal KwotaDodatkowa { get; set; }
        public string Opis { get; set; }
        public Date Data { get; set; }
    }
}
