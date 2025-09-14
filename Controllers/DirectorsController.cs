using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Data;
using MovieCatalogApi.Models;

namespace MovieCatalogApi.Controllers
{
    [ApiController]
    [Route("api/directors")]
    public class DirectorsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DirectorsController(AppDbContext db) => _db = db;

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Director>>> GetAll()
        {
            var directors = await _db.Directors.Include(d => d.Movies).ToListAsync();
            return Ok(directors);
        }

       
        [HttpGet("{id:int}", Name = "GetDirectorById")]
        public async Task<ActionResult<Director>> GetById(int id)
        {
            var director = await _db.Directors.Include(d => d.Movies).FirstOrDefaultAsync(d => d.Id == id);
            if (director == null) return NotFound(new { Message = $"Director with id {id} not found." });
            return Ok(director);
        }

    
        [HttpPost]
        public async Task<ActionResult<Director>> Create([FromBody] Director director)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _db.Directors.Add(director);
            await _db.SaveChangesAsync();
            return CreatedAtRoute("GetDirectorById", new { id = director.Id }, director);
        }

        
        [HttpGet("{directorId:int}/movies")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMoviesByDirector(int directorId)
        {
            var director = await _db.Directors.Include(d => d.Movies).FirstOrDefaultAsync(d => d.Id == directorId);
            if (director == null) return NotFound(new { Message = $"Director with id {directorId} not found." });
            return Ok(director.Movies);
        }

      
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Director update)
        {
            if (id != update.Id) return BadRequest(new { Message = "Id in URL and body do not match." });
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var director = await _db.Directors.FindAsync(id);
            if (director == null) return NotFound(new { Message = $"Director with id {id} not found." });

            director.Name = update.Name;
            await _db.SaveChangesAsync();
            return Ok(director);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var director = await _db.Directors.FindAsync(id);
            if (director == null) return NotFound(new { Message = $"Director with id {id} not found." });

            _db.Directors.Remove(director);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
