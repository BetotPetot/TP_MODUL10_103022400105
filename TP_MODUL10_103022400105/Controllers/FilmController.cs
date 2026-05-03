using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_NIM.Models;

namespace TP_MODUL10_NIM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        public static List<Film> filmList = new List<Film>
        {
            // Sample data
            new Film
            {
                Judul = "Inception",
                Sutradara = "Christopher Nolan",
                Tahun = "2010",
                Genre = "Sci-Fi",
                Rating = "9.0"
            },

            new Film
            {
                Judul = "Interstellar",
                Sutradara = "Christopher Nolan",
                Tahun = "2014",
                Genre = "Sci-Fi",
                Rating = "8.7"
            },

            new Film
            {
                Judul = "Parasite",
                Sutradara = "Bong Joon-ho",
                Tahun = "2019",
                Genre = "Thriller",
                Rating = "8.6"
            }
        };

        // GET api/Film
        [HttpGet]
        public ActionResult<List<Film>> GetAll()
        {
            return filmList;
        }

        // GET api/Film/1
        [HttpGet("{id}")]
        public ActionResult<Film> GetById(int id)
        {
            return filmList[id];
        }

        // POST api/Film
        [HttpPost]
        public ActionResult Post(Film film)
        {
            filmList.Add(film);
            return Ok();
        }

        // DELETE api/Film/1
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            filmList.RemoveAt(id);
            return Ok();
        }
    }
}