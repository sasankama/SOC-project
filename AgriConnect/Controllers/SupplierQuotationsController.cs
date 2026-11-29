using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Data;
using AgriConnect.Models;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierQuotationsController : ControllerBase
    {
        private readonly AgriConnectDbContext _context;

        public SupplierQuotationsController(AgriConnectDbContext context)
        {
            _context = context;
        }

        // GET: api/supplierquotations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierQuotation>>> GetQuotations()
        {
            return await _context.SupplierQuotations.ToListAsync();
        }

        // POST: api/supplierquotations (Suppliers send quotes)
        [HttpPost]
        public async Task<ActionResult<SupplierQuotation>> PostQuotation(SupplierQuotation quotation)
        {
            _context.SupplierQuotations.Add(quotation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetQuotations), new { id = quotation.Id }, quotation);
        }

        // PUT: api/supplierquotations/5/accept (Farmer accepts a quotation)
        [HttpPut("{id}/accept")]
        public async Task<IActionResult> AcceptQuotation(int id)
        {
            var quotation = await _context.SupplierQuotations.FindAsync(id);
            if (quotation == null)
            { 
                return NotFound();
            }

            quotation.Status = "Accepted";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}