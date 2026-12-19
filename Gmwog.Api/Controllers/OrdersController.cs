using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/orders")]
    [JwtAuthorize]
    public sealed class OrdersController : BaseApiController
    {
        private readonly OrderService _service;

        public OrdersController(OrderService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetHistory(string sort = "desc")
        {
            return Ok(_service.GetHistory(CurrentUserId, sort));
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetOrder(int id)
        {
            return Ok(_service.GetOrder(CurrentUserId, id));
        }

        [HttpPost]
        [Route("from-cart")]
        public IHttpActionResult CreateFromCart(CheckoutRequest request)
        {
            return Ok(_service.CreateFromCart(CurrentUserId, request));
        }

        [HttpPost]
        [Route("buy-now")]
        public IHttpActionResult BuyNow(BuyNowRequest request)
        {
            return Ok(_service.BuyNow(CurrentUserId, request));
        }
    }
}
