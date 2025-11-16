using System.Net;

namespace CleanArchitecture.Domain.Entities.Base
{
    public class SecResponse
    {
        public HttpStatusCode Status { get; set; }
        public object JSON { get; set; }
        public string? Location { get; set; }
        public SecResponse(HttpStatusCode status, object json, string? location = null)
        {
            Status = status;
            JSON = json;
            Location = location;
        }
    }

    public class SecResponse<T>
    {
        public HttpStatusCode Status { get; set; }
        public T JSON { get; set; }

        public SecResponse(HttpStatusCode status, T json)
        {
            Status = status;
            JSON = json;
        }
    }

}
