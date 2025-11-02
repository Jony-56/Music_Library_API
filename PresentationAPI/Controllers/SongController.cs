using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Music_Library_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/song")]
    public class SongController : ApiController
    {
        // ---------- CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = SongServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = SongServices.Get(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Song not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(SongDTO song)
        {
            if (song == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

            var data = SongServices.Create(song);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, SongDTO song)
        {
            song.Id = id;
            var data = SongServices.Update(song);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Song not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = SongServices.Delete(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Song not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- EXTRA FEATURES ----------

        // 1️⃣ Get all songs by a specific artist
        [HttpGet]
        [Route("artist/{artistId}")]
        public HttpResponseMessage GetSongsByArtist(int artistId)
        {
            var data = SongServices.GetSongsByArtist(artistId);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No songs found for this artist.");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // 2️⃣ Get songs by genre
        [HttpGet]
        [Route("genre/{genre}")]
        public HttpResponseMessage GetSongsByGenre(string genre)
        {
            var data = SongServices.GetSongsByGenre(genre);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, $"No songs found for genre '{genre}'.");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // 3️⃣ Get total album duration
        [HttpGet]
        [Route("album-duration/{albumId}")]
        public HttpResponseMessage GetAlbumDuration(int albumId)
        {
            var duration = SongServices.GetTotalDurationByAlbum(albumId);
            return Request.CreateResponse(HttpStatusCode.OK, new
            {
                albumId,
                totalDurationMinutes = duration
            });
        }

        // 4️⃣ Top played songs
        [HttpGet]
        [Route("top/{count?}")]
        public HttpResponseMessage GetTopPlayedSongs(int count = 5)
        {
            var data = SongServices.GetTopPlayedSongs(count);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No songs found.");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
