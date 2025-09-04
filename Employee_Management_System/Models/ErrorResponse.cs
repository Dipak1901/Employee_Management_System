namespace Employee_Management_System.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;

        // Optional: validation errors or other details
        public Dictionary<string, string[]?>? Errors { get; set; }

        // Only include stack trace in Development
        public string? Details { get; set; }
    }
}
