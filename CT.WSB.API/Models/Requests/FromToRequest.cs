using Soneta.Business;
using Soneta.Types;

namespace CT.WSB.API.Models.Requests
{
    public class FromToRequest
    {
        public FromToRequest()
        {

        }

        [Required]
        public Date From { get; set; } = Date.MinValue;
        [Required]
        public Date To { get; set; } = Date.MaxValue;
        public string Definicja { get; set; } = "";
    }
}