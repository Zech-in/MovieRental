using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.PaymentProviders;

namespace MovieRental.Rental
{
    public class RentalFeatures : IRentalFeatures
    {
        private readonly MovieRentalDbContext _movieRentalDb;

        public RentalFeatures(MovieRentalDbContext movieRentalDb)
        {
            _movieRentalDb = movieRentalDb;
        }

        //dropped to implement payment processing
        public async Task<Rental> SaveRentalAsync(Rental rental)
        {
            _movieRentalDb.Rentals.Add(rental);
            await _movieRentalDb.SaveChangesAsync();
            return rental;
        }

        /// <summary>
        /// returns a list of all the rentals of a certain customer name
        /// </summary>
        /// <param name="customerName"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Rental>> GetRentalsByCustomerNameAsync(string customerName)
        {
            return await _movieRentalDb.Rentals
                .Include(r => r.Customer)
                .Include(r => r.Movie)
                .Where(r => r.Customer != null && r.Customer.Name == customerName) //comparison is case sensitive because otherwise may disable index usage and slow down search
                .ToListAsync();
        }

        //============================================= PAYMENT PROCESSING METHODS ===========================================

        /// <summary>
        /// Async method to temporarily store rental on a separate table while waiting for payment
        /// </summary>
        /// <param name="pendingRental"></param>
        public async Task AddPendingRentalAsync(string sessionId, Rental rental)
        {
            var pendingRental = new PendingRental
            {
                SessionId = sessionId,
                MovieId = rental.MovieId,
                CustomerId = rental.CustomerId,
                DaysRented = rental.DaysRented,
                PaymentMethod = rental.PaymentMethod
            };
            _movieRentalDb.PendingRentals.Add(pendingRental);
            await _movieRentalDb.SaveChangesAsync();
        }

        public async Task<Rental> ConfirmPendingRentalAsync(string sessionId)
        {
            var pendingRental = await _movieRentalDb.PendingRentals.FirstOrDefaultAsync(p => p.SessionId == sessionId);

            if (pendingRental == null)
                throw new InvalidOperationException($"No pending rental found for session '{sessionId}'.");

            var rental = new Rental
            {
                MovieId = pendingRental.MovieId,
                CustomerId = pendingRental.CustomerId,
                PaymentMethod = pendingRental.PaymentMethod,
                DaysRented = pendingRental.DaysRented
            };
            _movieRentalDb.Rentals.Add(rental);
            _movieRentalDb.PendingRentals.Remove(pendingRental);
            await _movieRentalDb.SaveChangesAsync();
            return rental;
        }

        public async Task CancelPedingRentalAsync(string sessionId)
        {
            var pendingRental = await _movieRentalDb.PendingRentals.FirstOrDefaultAsync(p => p.SessionId == sessionId);
            if (pendingRental != null)
            {
                _movieRentalDb.PendingRentals.Remove(pendingRental);
                await _movieRentalDb.SaveChangesAsync();
            }
        }
    }
}
