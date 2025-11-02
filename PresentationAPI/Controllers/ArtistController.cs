using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Music_Library_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/artist")]
    public class ArtistController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = ArtistServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ArtistServices.Get(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Artist not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(ArtistDTO artist)
        {
            if (artist == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

            var data = ArtistServices.Create(artist);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, ArtistDTO artist)
        {
            artist.Id = id;
            var data = ArtistServices.Update(artist);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Artist not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = ArtistServices.Delete(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Artist not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
