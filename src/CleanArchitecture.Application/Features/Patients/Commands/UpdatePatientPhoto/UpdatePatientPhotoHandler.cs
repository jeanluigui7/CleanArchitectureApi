using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Features.Patients.Commands.UpdatePatientPhoto
{
    public sealed class UpdatePatientPhotoHandler
          : IRequestHandler<UpdatePatientPhotoCommand, SecResponse>
    {
        private readonly IPatientRepository _repo;

        public UpdatePatientPhotoHandler(IPatientRepository repo) => _repo = repo;

        public async Task<SecResponse> Handle(UpdatePatientPhotoCommand c, CancellationToken ct)
        {
            var ok = await _repo.UpdatePhotoAsync(c.PatientId, c.FileName, c.Url, c.Content, c.ContentType, ct);

            if (!ok)
            {
                return new SecResponse(HttpStatusCode.BadRequest, new BaseResponse<bool>
                {
                    Message = "No se pudo actualizar la foto del paciente.",
                    TypeMessage = MessageType.Error,
                    Payload = false
                });
            }

            return new SecResponse(HttpStatusCode.OK, new BaseResponse<bool>
            {
                Code = 200,
                Message = "Foto del paciente actualizada.",
                TypeMessage = MessageType.Success,
                Payload = true
            });
        }
    }
}
