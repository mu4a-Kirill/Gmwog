using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace Gmwog.Api.Infrastructure
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any() ||
                actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
                return;

            var authorization = actionContext.Request.Headers.Authorization;
            var principal = authorization != null &&
                            string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
                ? JwtTokenService.ValidateToken(authorization.Parameter)
                : null;

            if (principal == null)
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Unauthorized,
                    new { message = "Требуется вход в аккаунт." });
                return;
            }

            Thread.CurrentPrincipal = principal;
            actionContext.RequestContext.Principal = principal;
            if (HttpContext.Current != null)
                HttpContext.Current.User = principal;

            if (!string.IsNullOrWhiteSpace(Roles))
            {
                var allowedRoles = Roles.Split(',')
                    .Select(role => role.Trim())
                    .Where(role => role.Length > 0);
                if (!allowedRoles.Any(principal.IsInRole))
                {
                    actionContext.Response = actionContext.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        new { message = "Недостаточно прав для этой операции." });
                }
            }
        }
    }
}
