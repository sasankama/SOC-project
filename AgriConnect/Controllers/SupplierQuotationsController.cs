using AgriConnect.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;
using System.Security.Claims;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SupplierQuotationsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public SupplierQuotationsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/supplierquotations
        [HttpGet]
        [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Officer + "," + AppRoles.Administrator)]
        public async Task<ActionResult<IEnumerable<SupplierQuotation>>> GetQuotations()
        {
            var quotations = _context.SupplierQuotations.AsQueryable();
            if (User.IsInRole(AppRoles.Farmer))
            {
                var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                quotations = quotations.Where(q => _context.SupplyRequests
                    .Any(r => r.Id == q.SupplyRequestId && r.FarmerId == farmerId));
            }

            return await quotations.ToListAsync();
        }

        // GET: api/supplierquotations/5
        [HttpGet("{id:int}")]
        [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Officer + "," + AppRoles.Administrator)]
        public async Task<ActionResult<SupplierQuotation>> GetQuotation(int id)
        {
            var quotation = await _context.SupplierQuotations.FindAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }

            if (User.IsInRole(AppRoles.Farmer))
            {
                var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var isOwner = await _context.SupplyRequests
                    .AnyAsync(r => r.Id == quotation.SupplyRequestId && r.FarmerId == farmerId);
                if (!isOwner)
                {
                    return NotFound();
                }
            }

            return quotation;
        }

        // POST: api/supplierquotations (Suppliers send quotes)
        [HttpPost]
        [Authorize(Roles = AppRoles.Supplier)]
        public async Task<ActionResult<SupplierQuotation>> PostQuotation(SupplierQuotation quotation)
        {
            var request = await _context.SupplyRequests.FindAsync(quotation.SupplyRequestId);
            if (request == null)
            {
                return NotFound(new { message = "Supply request not found." });
            }

            if (!string.Equals(request.Status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new { message = "Quotations can only be submitted for approved supply requests." });
            }

            quotation.SupplierId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            quotation.DeliveryEstimation = quotation.DeliveryEstimation.Trim();
            quotation.Status = "Pending";

            if (string.IsNullOrWhiteSpace(quotation.SupplierId) || string.IsNullOrWhiteSpace(quotation.DeliveryEstimation))
            {
                return BadRequest(new { message = "Supplier ID and delivery estimation are required." });
            }

            _context.SupplierQuotations.Add(quotation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetQuotation), new { id = quotation.Id }, quotation);
        }

        // PUT: api/supplierquotations/5/accept (Farmer accepts a quotation)
        [HttpPut("{id}/accept")]
        [Authorize(Roles = AppRoles.Farmer + "," + AppRoles.Administrator)]
        public async Task<IActionResult> AcceptQuotation(int id)
        {
            var quotation = await _context.SupplierQuotations.FindAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }

            if (User.IsInRole(AppRoles.Farmer))
            {
                var farmerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var isOwner = await _context.SupplyRequests
                    .AnyAsync(r => r.Id == quotation.SupplyRequestId && r.FarmerId == farmerId);
                if (!isOwner)
                {
                    return NotFound();
                }
            }

            quotation.Status = "Accepted";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}