using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplyRequestsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public SupplyRequestsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/supplyrequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplyRequest>>> GetSupplyRequests()
        {
            return await _context.SupplyRequests
                .Where(r => r.FarmerId != "" && r.ItemName != "" && r.Quantity > 0)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // POST: api/supplyrequests
        [HttpPost]
        public async Task<ActionResult<SupplyRequest>> PostSupplyRequest(SupplyRequest supplyRequest)
        {
            supplyRequest.FarmerId = supplyRequest.FarmerId?.Trim() ?? string.Empty;
            supplyRequest.ItemName = supplyRequest.ItemName?.Trim() ?? string.Empty;
            supplyRequest.DeliveryLocation = supplyRequest.DeliveryLocation?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(supplyRequest.FarmerId) ||
                string.IsNullOrWhiteSpace(supplyRequest.ItemName) ||
                string.IsNullOrWhiteSpace(supplyRequest.DeliveryLocation) ||
                supplyRequest.Quantity <= 0)
            {
                return BadRequest(new { message = "Farmer ID, item name, quantity, and delivery location are required." });
            }

            if (supplyRequest.PreferredDate == default)
            {
                supplyRequest.PreferredDate = DateTime.UtcNow.Date.AddDays(7);
            }

            supplyRequest.Status = "Pending";
            supplyRequest.CreatedAt = DateTime.UtcNow;

            _context.SupplyRequests.Add(supplyRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplyRequests), new { id = supplyRequest.Id }, supplyRequest);
        }
    }
}