using Gmwog.Api.DTO;
using Gmwog.Api.Infrastructure;
using Gmwog.Api.Services;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    [RoutePrefix("api/auth")]
    public sealed class AuthController : BaseApiController
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register(RegisterRequest request)
        {
            return Ok(_service.Register(request));
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(LoginRequest request)
        {
            return Ok(_service.Login(request));
        }

        [HttpGet]
        [Route("me")]
        [JwtAuthorize]
        public IHttpActionResult Me()
        {
            return Ok(_service.GetUser(CurrentUserId));
        }
    }
}
