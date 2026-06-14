namespace Sake_Marketing_Soluations.Models
{
    public class ConsultationRequestDto
    {
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string CompanyName { get; set; }
        public string EstimatedBudget { get; set; }
    }
}
