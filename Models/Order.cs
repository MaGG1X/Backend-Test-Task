using Backend.Models;

namespace Backend.Models
{
    public class Order
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; }

        public int ClientId { get; set; }

        public Client? Client { get; set; }
    }
}