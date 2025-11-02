using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Music_Library_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/musicreport")]
    public class MusicReportController : ApiController
    {
        // 1️⃣ Genre-wise Song Count
        [HttpGet]
        [Route("genres")]
        public HttpResponseMessage GetGenreSongCount()
        {
            var data = MusicReportServices.GetGenreSongCount();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        // 2️⃣ Total Songs
        [HttpGet]
        [Route("total-songs")]
        public HttpResponseMessage GetTotalSongs()
        {
            var total = MusicReportServices.GetTotalSongs();
            return Request.CreateResponse(HttpStatusCode.OK, new { totalSongs = total });
        }

        // 3️⃣ Average Duration
        [HttpGet]
        [Route("average-duration")]
        public HttpResponseMessage GetAverageDuration()
        {
            var avg = MusicReportServices.GetAverageDuration();
            return Request.CreateResponse(HttpStatusCode.OK, new { averageDurationMinutes = avg });
        }

        // 4️⃣ Top Played Songs
        [HttpGet]
        [Route("top/{count}")]
        public HttpResponseMessage GetTopPlayedSongs(int count)
        {
            var data = MusicReportServices.GetTopPlayedSongs(count);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
