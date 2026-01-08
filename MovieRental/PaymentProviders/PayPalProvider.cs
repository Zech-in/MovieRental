using System.Text.Json;

namespace MovieRental.PaymentProviders
{
    public class PayPalProvider : IPaymentProvider
    {
        public string ProviderName => "PayPal";
        
        public Task<PaymentSessionResult> CreatePaymentSessionAsync(double price, object metadata)
        {
            //mocking the creation of a sessionId
            var sessionId = Guid.NewGuid().ToString();

            return Task.FromResult(new PaymentSessionResult
            {
                SessionId = sessionId,
                RedirectUrl = $"https://paypal.local/pay/{sessionId}"
            });
        }

        public PaymentWebhookResult ProcessWebhook(string payload)
        {
            try
            {
                var json = JsonDocument.Parse(payload);

                string sessionId = json.RootElement.TryGetProperty("SessionId", out var sessionProp)
                    ? sessionProp.GetString() ?? string.Empty
                    : string.Empty;

                double amount = json.RootElement.TryGetProperty("Amount", out var amountProp)
                    ? amountProp.GetDouble()
                    : 0;

                PaymentStatus status = json.RootElement.TryGetProperty("Status", out var statusProp)
                    ? (PaymentStatus)statusProp.GetInt32()
                    : PaymentStatus.Pending;

                var metadata = new Dictionary<string, object?>();

                if (json.RootElement.TryGetProperty("metadata", out var metadataProp))
                {
                    foreach (var prop in metadataProp.EnumerateObject())
                    {
                        metadata[prop.Name] = prop.Value.ValueKind switch
                        {
                            JsonValueKind.Number => prop.Value.TryGetDouble(out double number) ? number : null,
                            JsonValueKind.String => prop.Value.GetString(),
                            JsonValueKind.True => true,
                            JsonValueKind.False => false,
                            _ => prop.Value.GetRawText()
                        };
                    }
                }

                return new PaymentWebhookResult
                {
                    Status = status,
                    SessionId = sessionId,
                    Amount = amount,
                    Metadata = metadata
                };
            }
            catch
            {
                return new PaymentWebhookResult
                {
                    Status = PaymentStatus.Failed,
                    SessionId = string.Empty,
                    Amount = 0,
                    Metadata = new Dictionary<string, object?>()
                };
            }
        }
    }
}
