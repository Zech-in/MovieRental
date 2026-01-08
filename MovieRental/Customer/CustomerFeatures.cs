using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Movie;

namespace MovieRental.Customer
{
    public class CustomerFeatures : ICustomerFeatures
    {
        private readonly MovieRentalDbContext _movieRentalDb;
        public CustomerFeatures(MovieRentalDbContext movieRentalDb)
        {
            _movieRentalDb = movieRentalDb;
        }
        /// <summary>
        /// Async saves on db a new Customer
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public async Task<Customer> SaveAsync(Customer customer)
        {
            _movieRentalDb.Customers.Add(customer);
            await _movieRentalDb.SaveChangesAsync();
            return customer;
        }

        /// <summary>
        /// Provides a paginated list of customers
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Customer>> GetAllAsync(int page = 1, int pageSize = 20)
        {
            return await _movieRentalDb.Customers
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}