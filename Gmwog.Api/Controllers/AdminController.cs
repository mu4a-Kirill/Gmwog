using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/admin")]
    [JwtAuthorize(Roles = "Admin")]
    public sealed class AdminController : BaseApiController
    {
        private readonly AdminService _service;
        private readonly CatalogService _catalog;

        public AdminController(AdminService service, CatalogService catalog)
        {
            _service = service;
            _catalog = catalog;
        }

        [HttpGet, Route("products")]
        public IHttpActionResult GetProducts()
        {
            return Ok(_catalog.GetProducts(null, null, null, null));
        }

        [HttpPost, Route("products")]
        public IHttpActionResult CreateProduct(SaveProductRequest request)
        {
            return Ok(_service.CreateProduct(request));
        }

        [HttpPut, Route("products/{id:int}")]
        public IHttpActionResult UpdateProduct(int id, SaveProductRequest request)
        {
            return Ok(_service.UpdateProduct(id, request));
        }

        [HttpGet, Route("categories")]
        public IHttpActionResult GetCategories()
        {
            return Ok(_catalog.GetCategories());
        }

        [HttpPost, Route("categories")]
        public IHttpActionResult CreateCategory(SaveCategoryRequest request)
        {
            return Ok(_service.SaveCategory(null, request));
        }

        [HttpPut, Route("categories/{id:int}")]
        public IHttpActionResult UpdateCategory(int id, SaveCategoryRequest request)
        {
            return Ok(_service.SaveCategory(id, request));
        }

        [HttpGet, Route("pickup-points")]
        public IHttpActionResult GetPickupPoints()
        {
            return Ok(_service.GetPickupPoints());
        }

        [HttpPost, Route("pickup-points")]
        public IHttpActionResult CreatePickupPoint(SavePickupPointRequest request)
        {
            return Ok(_service.SavePickupPoint(null, request));
        }

        [HttpPut, Route("pickup-points/{id:int}")]
        public IHttpActionResult UpdatePickupPoint(int id, SavePickupPointRequest request)
        {
            return Ok(_service.SavePickupPoint(id, request));
        }

        [HttpGet, Route("orders")]
        public IHttpActionResult GetOrders()
        {
            return Ok(_service.GetOrders());
        }

        [HttpGet, Route("order-statuses")]
        public IHttpActionResult GetStatuses()
        {
            return Ok(_service.GetStatuses());
        }

        [HttpPut, Route("orders/{id:int}/status")]
        public IHttpActionResult UpdateOrderStatus(int id, UpdateOrderStatusRequest request)
        {
            _service.UpdateOrderStatus(id, request == null ? 0 : request.OrderStatusId);
            return Ok();
        }

        [HttpDelete, Route("reviews/{id:int}")]
        public IHttpActionResult DeleteReview(int id)
        {
            _service.DeleteReview(id);
            return Ok();
        }
    }
}
