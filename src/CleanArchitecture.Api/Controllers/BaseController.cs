using CleanArchitecture.Domain.Entities.Base;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CleanArchitecture.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected ActionResult GetResult(SecResponse response)
        {
            if (response is null)
                return StatusCode((int)HttpStatusCode.InternalServerError);

            switch (response.Status)
            {
                case HttpStatusCode.OK:
                    return Ok(response.JSON);
                case HttpStatusCode.Created:
                    if (!string.IsNullOrWhiteSpace(response.Location))
                        Response.Headers.Location = response.Location;
                    return StatusCode((int)HttpStatusCode.Created, response.JSON);
                case HttpStatusCode.NoContent:
                    return NoContent();
                case HttpStatusCode.BadRequest:
                    return BadRequest(response.JSON);
                case HttpStatusCode.Unauthorized:
                    return Unauthorized(response.JSON);
                case HttpStatusCode.Forbidden:
                    return StatusCode((int)HttpStatusCode.Forbidden, response.JSON);
                case HttpStatusCode.Conflict:
                    return Conflict(response.JSON);
                case HttpStatusCode.UnprocessableEntity:
                    return UnprocessableEntity(response.JSON);
                case HttpStatusCode.InternalServerError:
                    return StatusCode((int)HttpStatusCode.InternalServerError, response.JSON);
                default:
                    // <= evita el 404 por defecto y respeta lo que pidas
                    return StatusCode((int)response.Status, response.JSON);
            }
        }

    }
}
