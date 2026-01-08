namespace MovieRental.PaymentProviders
{
    public interface IPaymentProvider
    {
        string ProviderName { get; }
        Task<PaymentSessionResult> CreatePaymentSessionAsync(double price, object metadata);

        PaymentWebhookResult ProcessWebhook(string payload);
    }
}
