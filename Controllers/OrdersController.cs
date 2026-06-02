using Backend.Api.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders(
            int? clientId,
            OrderStatus? status,
            DateTime? from,
            DateTime? to,
            int page = 1,
            int pageSize = 10)
        {
            var query = _context.Orders
                .Include(o => o.Client)
                .AsQueryable();

            if (clientId.HasValue)
                query = query.Where(o => o.ClientId == clientId);

            if (status.HasValue)
                query = query.Where(o => o.Status == status);

            if (from.HasValue)
                query = query.Where(o => o.CreatedAt >= from);

            if (to.HasValue)
                query = query.Where(o => o.CreatedAt <= to);

            var total = await query.CountAsync();

            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                total,
                data = orders
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            var order = new Order
            {
                Amount = dto.Amount,
                CreatedAt = dto.CreatedAt,
                Status = dto.Status,
                ClientId = dto.ClientId
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateOrderDto dto)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            order.Amount = dto.Amount;
            order.Status = dto.Status;
            order.ClientId = dto.ClientId;

            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}