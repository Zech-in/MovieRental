using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MovieRental.Rental
{
    public class PendingRental
    {
        [Key]
        public int Id { get; set; }
        public int DaysRented { get; set; }
        [ForeignKey("Movie")]
        public int MovieId { get; set; }
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public required string PaymentMethod { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
