namespace CT.WSB.API.Models
{
    public class AnswerStatusModelResponse<T>
    {
        public string Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Object { get; set; }
    }
}
