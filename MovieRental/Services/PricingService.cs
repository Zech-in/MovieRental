namespace MovieRental.Services
{
    public class PricingService : IPricingService
    {
        public async Task<double> CalculatePrice(int movieId, int daysRented)
        {
            //here the service could look up the movie by its id to calculate a price. I'll hardcode a cost of 5 per day
            return await Task.FromResult<double>(5 * daysRented);
        }
    }
}
