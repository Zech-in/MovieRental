namespace MovieRental.PaymentProviders
{
    /// <summary>
    /// model for webhook testing in swagger. If there is no model declared swagger won't let me edit the payload
    /// </summary>
    public class PaymentWebhookDto
    {
        public string Provider { get; set; } = string.Empty;
        public string SessionId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public Dictionary<string, object>? Metadata { get; set; }
        public PaymentStatus Status { get; set; }
    }
}
