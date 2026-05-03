using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400044.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        private static List<Film> films = new List<Film>
        {
            new Film("Inception", "Christopher Nolan", "2010", "Sci-Fi", 9.0),
            new Film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", 8.7),
            new Film("Parasite", "Bong Joon-ho", "2019", "Thriller", 8.6)
        };

        [HttpGet]
        public ActionResult<List<Film>> GetAllFilm()
        {
            return films;
        }

        [HttpGet("{id}")]
        public ActionResult<Film> GetFilmById(int id)
        {
            if (id < 0 || id >= films.Count)
            {
                return NotFound();
            }

            return films[id];
        }

        [HttpPost]
        public ActionResult AddFilm([FromBody] Film film)
        {
            films.Add(film);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteFilm(int id)
        {
            if (id < 0 || id >= films.Count)
            {
                return NotFound();
            }

            films.RemoveAt(id);
            return Ok();
        }
    }
}
