using Backend.Models;

namespace Backend.DTOs
{
    public class UpdateOrderDto
    {
        public decimal Amount { get; set; }

        public OrderStatus Status { get; set; }

        public int ClientId { get; set; }
    }
}