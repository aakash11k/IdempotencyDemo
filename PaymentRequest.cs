namespace IdempotencyDemo.Models
{
    public class PaymentRequest
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal Amount { get; set; }
    }
}
