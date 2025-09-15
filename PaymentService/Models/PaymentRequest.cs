namespace PaymentService.Models
{
    public class PaymentRequest
    {
        public string CardNumber { get; set; }=string.Empty;
        public string CardHolderName { get; set; }=string.Empty;
        public string ExpireDate {  get; set; }=string.Empty;
        public int CVV { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "RUB";
    }
}
