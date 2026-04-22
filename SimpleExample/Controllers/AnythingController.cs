using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleExample.Data;
using SimpleExample.Models;

namespace SimpleExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnythingController : ControllerBase
    {
        private readonly AnythingContext _context;

        public AnythingController(AnythingContext context)
        {
            _context = context;
        }

        // GET: api/Anything
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Anything>>> GetAnythings()
        {
            return await _context.Anythings.ToListAsync();
        }

        // GET: api/Anything/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Anything>> GetAnything(int id)
        {
            var anything = await _context.Anythings.FindAsync(id);

            if (anything == null)
            {
                return NotFound();
            }

            return anything;
        }

        // PUT: api/Anything/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnything(int id, Anything anything)
        {
            if (id != anything.Id)
            {
                return BadRequest();
            }

            _context.Entry(anything).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnythingExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Anything
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Anything>> PostAnything(Anything anything)
        {
            _context.Anythings.Add(anything);
            await _context.SaveChangesAsync();

            return Ok("New data added to the database" +
                    $"\nAddad data-values:\nString: {anything.String}\nDecimal: {anything.Decimal}\nBoolian: {anything.Bool}\nDateTime: {anything.DateTime}");
        }

        // DELETE: api/Anything/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnything(int id)
        {
            var anything = await _context.Anythings.FindAsync(id);
            if (anything == null)
            {
                return NotFound();
            }

            _context.Anythings.Remove(anything);
            await _context.SaveChangesAsync();

            return Ok("Data has been deleted from the database!");
        }

        private bool AnythingExists(int id)
        {
            return _context.Anythings.Any(e => e.Id == id);
        }
    }
}
