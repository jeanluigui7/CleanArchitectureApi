using System.Net;
using CleanArchitecture.Api.Options;      
using CleanArchitecture.Domain.Entities.Base;  
using CleanArchitecture.Application.DTOs.Patient;
using CleanArchitecture.Application.Features.Patients.Commands.CreatePatients;
using CleanArchitecture.Application.Features.Patients.Commands.DeletePatients;
using CleanArchitecture.Application.Features.Patients.Commands.UpdatePatients;
using CleanArchitecture.Application.Features.Patients.Queries.GetPatients;
using CleanArchitecture.Application.Features.Patients.Queries.GetPatientsPaged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using CleanArchitecture.Application.Features.Patients.Commands.UpdatePatientPhoto;

namespace CleanArchitecture.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class PatientsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IOptions<StorageOptions> _storage;
    private readonly IWebHostEnvironment _env;

    public PatientsController(IMediator mediator, IOptions<StorageOptions> storage, IWebHostEnvironment env)
    {
        _mediator = mediator;
        _storage = storage;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
                                        [FromQuery] string? search = null, CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetPatientsPagedQuery(page, pageSize, search), ct);
        return GetResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPatientByIdQuery(id), ct);
        return GetResult(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<ActionResult> Create([FromForm] PatientCreateDto form, CancellationToken ct)
    {
        var dto = new PatientCreateDto(form.PhotoFile, form.Photo, form.FirstName, form.LastName, form.DocumentNumber,
                                       form.BirthDate, form.Phone, form.Email, form.IsActive);

        var createRes = await _mediator.Send(new CreatePatientCommand(dto), ct);
        var createdId = (createRes.JSON as BaseResponse<int>)?.Payload ?? 0;
        if (createdId <= 0)
            return GetResult(createRes);

        string? fileName = null;
        string? url = null;
        string? contentType = null;
        byte[]? bytes = null;

        if (form.PhotoFile is not null && form.PhotoFile.Length > 0)
        {
            if (!form.PhotoFile.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                return GetResult(new SecResponse(HttpStatusCode.BadRequest, BaseResponse<object>.Fail("El archivo debe ser una imagen", 400)));

            var opts = _storage.Value;
            var physical = opts.PatientsPath; 
            Directory.CreateDirectory(physical);

            contentType = form.PhotoFile.ContentType;
            await using (var ms = new MemoryStream())
            {
                await form.PhotoFile.CopyToAsync(ms, ct);
                bytes = ms.ToArray();
            }

            fileName = $"{Guid.NewGuid():N}_{Path.GetFileName(form.PhotoFile.FileName)}";
            var fullPath = Path.Combine(physical, fileName);
            await System.IO.File.WriteAllBytesAsync(fullPath, bytes, ct);

            if (!string.IsNullOrWhiteSpace(opts.RequestPath))
            {
                var basePath = opts.RequestPath.TrimEnd('/');
                url = $"{basePath}/{fileName}";
            }

            var updRes = await _mediator.Send(new UpdatePatientPhotoCommand(
                PatientId: createdId,
                FileName: fileName,
                Url: url,
                Content: bytes,
                ContentType: contentType
            ), ct);

            if (updRes is not null && updRes.Status == HttpStatusCode.BadRequest)
                return GetResult(updRes);
        }

        var body = new BaseResponse<object>
        {
            Code = 200,
            Message = "Paciente creado correctamente",
            TypeMessage = MessageType.Success,
            Payload = new { id = createdId, photoFileName = fileName, photoUrl = url, contentType }
        };

        var location = $"/api/v1/patients/{createdId}";
        var sec = new SecResponse(HttpStatusCode.Created, body, location);

        return GetResult(sec);
    }



    [HttpPut("{id:int}")]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<ActionResult> Update([FromRoute] int id, [FromBody] PatientUpdateDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdatePatientCommand(id, dto), ct);
        return GetResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeletePatientCommand(id), ct); 
        return GetResult(result);
    }
}
