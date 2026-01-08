namespace MovieRental.Customer
{
    public interface ICustomerFeatures
    {
        Task<Customer> SaveAsync(Customer customer);
        Task<IEnumerable<Customer>> GetAllAsync(int page = 1, int pageSize = 20);
    }
}
