using CT.WSB.API.Models.Requests;
using System.Collections.Generic;

namespace CT.WSB.API.Models.Responses
{
    public class PozycjaResponse : PozycjaRequest
    {
        public int ID { get; set; }
        public decimal SumaVAT { get; set; }
        public decimal SumaNetto { get; set; }
        public new List<OpisAnalitycznyResponse> OpisyAnalityczne { get; set; }
    }
}
