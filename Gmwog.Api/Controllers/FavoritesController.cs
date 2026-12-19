using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/favorites")]
    [JwtAuthorize]
    public sealed class FavoritesController : BaseApiController
    {
        private readonly FavoritesService _service;

        public FavoritesController(FavoritesService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetFavorites()
        {
            return Ok(_service.GetFavorites(CurrentUserId));
        }

        [HttpPost]
        [Route("{productId:int}")]
        public IHttpActionResult Add(int productId)
        {
            _service.Add(CurrentUserId, productId);
            return Ok();
        }

        [HttpDelete]
        [Route("{productId:int}")]
        public IHttpActionResult Remove(int productId)
        {
            _service.Remove(CurrentUserId, productId);
            return Ok();
        }

        [HttpPost]
        [Route("{productId:int}/move-to-cart")]
        public IHttpActionResult MoveToCart(int productId)
        {
            _service.MoveToCart(CurrentUserId, productId);
            return Ok();
        }
    }
}
