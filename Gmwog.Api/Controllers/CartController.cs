using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/cart")]
    [JwtAuthorize]
    public sealed class CartController : BaseApiController
    {
        private readonly CartService _service;

        public CartController(CartService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetCart()
        {
            return Ok(_service.GetCart(CurrentUserId));
        }

        [HttpPost]
        [Route("items/{productId:int}")]
        public IHttpActionResult Add(int productId, CartItemRequest request)
        {
            _service.Add(CurrentUserId, productId, request == null ? 0 : request.Quantity);
            return Ok(_service.GetCart(CurrentUserId));
        }

        [HttpPut]
        [Route("items/{productId:int}")]
        public IHttpActionResult Update(int productId, CartItemRequest request)
        {
            _service.Update(CurrentUserId, productId, request == null ? 0 : request.Quantity);
            return Ok(_service.GetCart(CurrentUserId));
        }

        [HttpDelete]
        [Route("items/{productId:int}")]
        public IHttpActionResult Remove(int productId)
        {
            _service.Remove(CurrentUserId, productId);
            return Ok(_service.GetCart(CurrentUserId));
        }
    }
}
