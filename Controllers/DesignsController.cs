using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestEDp.Data;
using TestEDp.Models;

namespace TestEDp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DesignsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/designs
        // This handles the saving. We removed ("save") to prevent the routing conflict.
        [HttpPost]
        public async Task<IActionResult> SaveDesign([FromBody] ShirtDesign design)
        {
            // 1. Validation
            if (design == null)
            {
                return BadRequest("Design data is null.");
            }

            // 2. ID Reset Logic
            // We force all IDs to 0 to ensure the database creates NEW rows 
            // instead of trying to update non-existent ones.
            design.Id = 0;
            if (design.Layers != null)
            {
                foreach (var layer in design.Layers)
                {
                    layer.Id = 0;
                    // Ensure the foreign key relationship is clear
                    layer.ShirtDesign = design;
                }
            }

            // 3. Save to Database
            try
            {
                _context.ShirtDesigns.Add(design);
                await _context.SaveChangesAsync();

                // Return success with the new ID
                return Ok(new { message = "Design saved successfully!", id = design.Id });
            }
            catch (Exception ex)
            {
                // Log the error (visible in your Output window)
                Console.WriteLine($"Error saving design: {ex.Message}");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // GET: api/designs/{id}
        // Example: api/designs/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesign(int id)
        {
            // We must use .Include() to fetch the layers/stickers too
            var design = await _context.ShirtDesigns
                                       .Include(d => d.Layers)
                                       .FirstOrDefaultAsync(d => d.Id == id);

            if (design == null)
            {
                return NotFound($"Design with ID {id} not found.");
            }

            return Ok(design);
        }

        // GET: api/designs
        // Optional: Get ALL designs to see a list
        [HttpGet]
        public async Task<IActionResult> GetAllDesigns()
        {
            var designs = await _context.ShirtDesigns
                                        .Include(d => d.Layers)
                                        .OrderByDescending(d => d.CreatedAt)
                                        .ToListAsync();
            return Ok(designs);
        }
    }
}