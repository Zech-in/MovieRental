namespace MovieRental.Rental;

public interface IRentalFeatures
{
    Task<Rental> SaveRentalAsync(Rental rental);
	Task<IEnumerable<Rental>> GetRentalsByCustomerNameAsync(string customerName);
	Task AddPendingRentalAsync(string sessionId, Rental rental);
    Task<Rental> ConfirmPendingRentalAsync(string sessionId);
    Task CancelPedingRentalAsync(string sessionId);

}