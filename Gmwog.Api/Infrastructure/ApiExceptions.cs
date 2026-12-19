using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace Gmwog.Api.Infrastructure
{
    public sealed class ApiException : Exception
    {
        public ApiException(HttpStatusCode statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public HttpStatusCode StatusCode { get; private set; }
    }

    public sealed class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var apiException = context.Exception as ApiException;
            var statusCode = apiException == null
                ? HttpStatusCode.InternalServerError
                : apiException.StatusCode;
            var message = apiException == null
                ? "Внутренняя ошибка сервера."
                : apiException.Message;

            context.Response = context.Request.CreateResponse(statusCode, new
            {
                message,
                detail = context.Exception.Message
            });
        }
    }
}
