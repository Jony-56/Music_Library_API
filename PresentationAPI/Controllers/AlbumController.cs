using BLL.DTOs;
using BLL.Services;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Music_Library_API.Controllers
{
    [EnableCors("*", "*", "*")]
    [RoutePrefix("api/album")]
    public class AlbumController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = AlbumServices.GetAll();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = AlbumServices.Get(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Album not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(AlbumDTO album)
        {
            if (album == null)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Invalid data");

            var data = AlbumServices.Create(album);
            return Request.CreateResponse(HttpStatusCode.Created, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, AlbumDTO album)
        {
            album.Id = id;
            var data = AlbumServices.Update(album);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Album not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = AlbumServices.Delete(id);
            if (data == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, "Album not found");

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
    }
}
