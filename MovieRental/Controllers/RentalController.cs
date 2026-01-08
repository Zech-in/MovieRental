using Microsoft.AspNetCore.Mvc;
using MovieRental.Movie;
using MovieRental.PaymentProviders;
using MovieRental.Rental;
using MovieRental.Services;
using System.Text.Json;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RentalController : ControllerBase
    {

        private readonly IRentalFeatures _features;
        private readonly IPaymentProviderFactory _paymentProviderFactory;
        private readonly IPricingService _princingService;

        public RentalController(IRentalFeatures features, IPaymentProviderFactory paymentProviderFactory, IPricingService pricingService)
        {
            _features = features;
            _paymentProviderFactory = paymentProviderFactory;
            _princingService = pricingService;
        }


        // Endpoint is commented to solve the second question, but later dropped to implement payment processing
        /// <summary>
        /// Endpoint to async save rentals
        /// </summary>
        /// <param name="rental"></param>
        /// <returns>the saved rental</returns>
        //[HttpPost]
        //public async Task<IActionResult> PostAsync([FromBody] Rental.Rental rental)
        //{
        //    return Ok(await _features.SaveRentalAsync(rental));
        //}


        /// <summary>
        /// Retrieves a list of Rental objs related to specified customer name.
        /// </summary>
        /// <param name="customerName">Case sensitive comparison</param>
        /// <returns>List of rental objs</returns>
        [HttpGet("customer/{customerName}")]
        public async Task<IActionResult> GetByCustomerNameAsync(string customerName)
        {
            var rentals = await _features.GetRentalsByCustomerNameAsync(customerName);
            return Ok(rentals);
        }

        //================================================== IMPLEMENTING THE PAYMENT SYSTEM ====================================

        /// <summary>
        /// Async method to create pending rental objects
        /// </summary>
        /// <param name="rental"></param>
        /// <returns>session Id and redirect Url of chosen payment service</returns>
        [HttpPost]
        public async Task<IActionResult> SavePendingRental([FromBody] Rental.Rental rental)
        {
            //here is the optimal place to define the rental price, not trusting the client but looking up on the DB
            double price = await _princingService.CalculatePrice(rental.MovieId, rental.DaysRented);

            var paymentProvider = _paymentProviderFactory.GetProvider(rental.PaymentMethod);
            var paymentSession = await paymentProvider.CreatePaymentSessionAsync(price, rental);

            //temporarily store the rental while waiting for payment
            await _features.AddPendingRentalAsync(paymentSession.SessionId, rental);

            return Ok(new
            {
                sessionId = paymentSession.SessionId,
                redirectUrl = paymentSession.RedirectUrl
            });
        }


        /// <summary>
        /// Webhook to confirm payment of a rental
        /// </summary>
        /// <returns></returns>
        [HttpPost("payment/webhook")]
        public async Task<IActionResult> PaymentWebHook([FromBody] PaymentWebhookDto webhook)
        {
            try
            {
                var paymentProvider = _paymentProviderFactory.GetProvider(webhook.Provider);
                string payload = JsonSerializer.Serialize(webhook);
                var result = paymentProvider.ProcessWebhook(payload);

                switch (result.Status)
                {
                    case PaymentStatus.Succeeded:
                        var rental = await _features.ConfirmPendingRentalAsync(result.SessionId);
                        break;

                    case PaymentStatus.Failed:
                        await _features.CancelPedingRentalAsync(result.SessionId);
                        break;

                    case PaymentStatus.Pending:
                        //do nothing for now, but can be used to schedule future tries, inform status for logs, trigger notifications, etc
                        break;
                }
                
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

    }
}
