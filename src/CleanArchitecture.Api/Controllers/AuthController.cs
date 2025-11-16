using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArchitecture.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth)=>_auth=auth;

    [HttpPost("register")][AllowAnonymous]
    public Task<AuthResultDto> Register([FromBody] AuthRegisterDto dto, CancellationToken ct) => _auth.RegisterAsync(dto, ct);

    [HttpPost("login")][AllowAnonymous]
    public Task<AuthResultDto> Login([FromBody] AuthLoginDto dto, CancellationToken ct) => _auth.LoginAsync(dto, ct);

    [HttpPost("refresh")][AllowAnonymous]
    public Task<AuthResultDto> Refresh([FromBody] RefreshRequestDto dto, CancellationToken ct) => _auth.RefreshAsync(dto, ct);

    [HttpGet("me")][Authorize]
    public IActionResult Me(){ var name = User.Identity?.Name ?? User.FindFirstValue(ClaimTypes.NameIdentifier); var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value); return Ok(new { name, roles }); }
}
