namespace MovieRental.PaymentProviders
{
    public class PaymentSessionResult
    {
        public required string SessionId { get; set; }
        public required string RedirectUrl { get; set; }
    }
}
