namespace MovieRental.PaymentProviders
{
    public enum PaymentStatus
    {
        Pending,
        Succeeded,
        Failed
    }
    public class PaymentWebhookResult
    {
        public PaymentStatus Status { get; set; }
        public required string SessionId { get; set; }
        public double Amount { get; set; }
        public required IDictionary<string, object?> Metadata { get; set; }
    }
}
