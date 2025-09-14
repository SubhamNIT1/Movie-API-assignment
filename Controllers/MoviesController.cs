using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Data;
using MovieCatalogApi.Models;

namespace MovieCatalogApi.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MoviesController(AppDbContext db) => _db = db;

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            var movies = await _db.Movies.Include(m => m.Director).ToListAsync();
            return Ok(movies);
        }

    
        [HttpGet("{id:int}", Name = "GetMovieById")]
        public async Task<ActionResult<Movie>> GetById(int id)
        {
            var movie = await _db.Movies.Include(m => m.Director).FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound(new { Message = $"Movie with id {id} not found." });
            return Ok(movie);
        }

       
        [HttpPost]
        public async Task<ActionResult<Movie>> Create([FromBody] Movie movie)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

          
            var director = await _db.Directors.FindAsync(movie.DirectorId);
            if (director == null) return BadRequest(new { Message = $"Director with id {movie.DirectorId} does not exist." });

            movie.Director = director;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();

            return CreatedAtRoute("GetMovieById", new { id = movie.Id }, movie);
        }

       
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Movie update)
        {
            if (id != update.Id) return BadRequest(new { Message = "Id in URL and body do not match." });
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound(new { Message = $"Movie with id {id} not found." });

            var director = await _db.Directors.FindAsync(update.DirectorId);
            if (director == null) return BadRequest(new { Message = $"Director with id {update.DirectorId} does not exist." });

            movie.Title = update.Title;
            movie.ReleaseYear = update.ReleaseYear;
            movie.DirectorId = update.DirectorId;

            await _db.SaveChangesAsync();
            return Ok(movie);
        }

   
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound(new { Message = $"Movie with id {id} not found." });

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
