using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/products")]
    public sealed class ProductsController : BaseApiController
    {
        private readonly CatalogService _service;

        public ProductsController(CatalogService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetProducts(string search = null, int? categoryId = null,
            decimal? minPrice = null, decimal? maxPrice = null)
        {
            return Ok(_service.GetProducts(search, categoryId, minPrice, maxPrice));
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetProduct(int id)
        {
            return Ok(_service.GetProduct(id));
        }

        [HttpGet]
        [Route("{id:int}/reviews")]
        public IHttpActionResult GetReviews(int id)
        {
            return Ok(_service.GetReviews(id));
        }

        [HttpPost]
        [Route("{id:int}/reviews")]
        [JwtAuthorize]
        public IHttpActionResult SaveReview(int id, ReviewRequest request)
        {
            return Ok(_service.SaveReview(CurrentUserId, id, request));
        }
    }

    [RoutePrefix("api/categories")]
    public sealed class CategoriesController : ApiController
    {
        private readonly CatalogService _service;

        public CategoriesController(CatalogService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetCategories()
        {
            return Ok(_service.GetCategories());
        }
    }

    [RoutePrefix("api/pickup-points")]
    public sealed class PickupPointsController : ApiController
    {
        private readonly CatalogService _service;

        public PickupPointsController(CatalogService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetPickupPoints()
        {
            return Ok(_service.GetActivePickupPoints());
        }
    }
}
