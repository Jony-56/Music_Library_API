using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Music_Library_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/playlist")]
    public class PlaylistController : ApiController
    {
        // ---------- BASIC CRUD ----------
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = PlaylistServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = PlaylistServices.Get(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Playlist not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(PlaylistDTO playlist)
        {
            if (playlist == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

            var data = PlaylistServices.Create(playlist);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, PlaylistDTO playlist)
        {
            playlist.Id = id;
            var data = PlaylistServices.Update(playlist);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Playlist not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = PlaylistServices.Delete(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Playlist not found");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ---------- ADVANCED FEATURES ----------

        // 🎧 Get all songs in a playlist
        [HttpGet]
        [Route("{id}/songs")]
        public HttpResponseMessage GetSongsInPlaylist(int id)
        {
            var data = PlaylistServices.GetSongsInPlaylist(id);
            if (data == null || data.Count == 0)
                return Request.CreateResponse(HttpStatusCode.NotFound, "No songs found in this playlist.");
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // ⏱️ Get total duration of a playlist
        [HttpGet]
        [Route("{id}/duration")]
        public HttpResponseMessage GetPlaylistDuration(int id)
        {
            var duration = PlaylistServices.GetPlaylistTotalDuration(id);
            return Request.CreateResponse(HttpStatusCode.OK, new
            {
                PlaylistId = id,
                TotalDuration = duration,
                Unit = "minutes"
            });
        }

        // ➕ Add song to playlist
        [HttpPost]
        [Route("{playlistId}/addsong/{songId}")]
        public HttpResponseMessage AddSongToPlaylist(int playlistId, int songId)
        {
            var message = PlaylistServices.AddSongToPlaylist(playlistId, songId);
            return Request.CreateResponse(HttpStatusCode.OK, new { Message = message });
        }

        // ➖ Remove song from playlist
        [HttpDelete]
        [Route("{playlistId}/removesong/{songId}")]
        public HttpResponseMessage RemoveSongFromPlaylist(int playlistId, int songId)
        {
            var message = PlaylistServices.RemoveSongFromPlaylist(playlistId, songId);
            return Request.CreateResponse(HttpStatusCode.OK, new { Message = message });
        }

        // 🆕 Create playlist with multiple songs
        [HttpPost]
        [Route("createwithsongs")]
        public HttpResponseMessage CreatePlaylistWithSongs(PlaylistCreateDTO dto)
        {
            var message = PlaylistServices.CreatePlaylistWithSongs(dto);
            return Request.CreateResponse(HttpStatusCode.OK, new { Message = message });
        }
    }
}
