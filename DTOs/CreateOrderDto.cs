using Backend.Models;

namespace Backend.DTOs
{
    public class CreateOrderDto
    {
        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; }

        public int ClientId { get; set; }
    }
}