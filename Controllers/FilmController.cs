using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400076.Controllers
{
    [Route("api/Film")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> _films = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" },
        };

        [HttpGet]
        public ActionResult<List<Film>> GetAll() => _films;

        [HttpGet("{index}")]
        public ActionResult<Film> GetByIndex(int index) => _films[index];

        [HttpPost]
        public ActionResult Add([FromBody] Film film)
        {
            _films.Add(film);
            return Ok();
        }

        [HttpDelete("{index}")]
        public ActionResult Delete(int index)
        {
            _films.RemoveAt(index);
            return Ok();
        }
    }
}