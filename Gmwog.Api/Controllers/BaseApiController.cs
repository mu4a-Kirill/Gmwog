using Gmwog.Api.Infrastructure;
using System;
using System.Security.Claims;
using System.Web.Http;

namespace Gmwog.Api.Controllers
{
    public abstract class BaseApiController : ApiController
    {
        protected int CurrentUserId
        {
            get
            {
                var principal = User as ClaimsPrincipal;
                var claim = principal == null
                    ? null
                    : principal.FindFirst(ClaimTypes.NameIdentifier);
                int userId;
                if (claim == null || !int.TryParse(claim.Value, out userId))
                    throw new ApiException(System.Net.HttpStatusCode.Unauthorized, "Не удалось определить пользователя.");
                return userId;
            }
        }
    }
}
