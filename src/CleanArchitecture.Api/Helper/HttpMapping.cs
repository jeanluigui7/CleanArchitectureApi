using CleanArchitecture.Domain.Entities.Base;
using System.Net;

namespace CleanArchitecture.Api.Helper
{
    public static class HttpMapping
    {
        public static HttpStatusCode ToHttpStatus(this BaseResponse<object> res, HttpStatusCode success = HttpStatusCode.OK)
            => res.TypeMessage == MessageType.Error || res.Code != 0 ? HttpStatusCode.BadRequest : success;
    }
}
