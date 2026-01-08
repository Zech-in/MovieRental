using MovieRental.Rental;

namespace MovieRental.Services
{
    public interface IPricingService
    {
        Task<double> CalculatePrice(int movieId, int daysRented);
    }
}
