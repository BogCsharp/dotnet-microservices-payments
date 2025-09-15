namespace PaymentService.Models
{
    public class PaymentResponse
    {
        public Guid PaymentId { get; set; }
        public string PaymentStatus { get; set; }
        public string Message {  get; set; }
        public DateTime CreatedAt {  get; set; }
    }
}
