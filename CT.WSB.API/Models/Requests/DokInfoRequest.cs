namespace CT.WSB.API.Models.Requests
{
    public class DokInfoRequest
    {
        public int Id { get; set; }
        public bool Opisany { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }
}
