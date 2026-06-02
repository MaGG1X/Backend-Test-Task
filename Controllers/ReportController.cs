using Backend.Api.Data;
using Backend.Models.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("birthday-orders")]
        public async Task<IActionResult> GetBirthdayOrders()
        {
            var result = await _context.BirthdayOrdersReports
                .FromSqlRaw("EXEC GetBirthdayCompletedOrders")
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("average-check")]
        public async Task<IActionResult> GetAverageCheck()
        {
            var result = await _context.AverageCheckReports
                .FromSqlRaw("EXEC GetAverageCheckByHour")
                .ToListAsync();

            return Ok(result);
        }
    }
}