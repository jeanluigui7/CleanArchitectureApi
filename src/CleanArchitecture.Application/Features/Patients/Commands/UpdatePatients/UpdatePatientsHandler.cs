using AutoMapper;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using MediatR;
using System.Net;

namespace CleanArchitecture.Application.Features.Patients.Commands.UpdatePatients
{
    public sealed class UpdatePatientHandler : IRequestHandler<UpdatePatientCommand, SecResponse>
    { 
        private readonly IPatientRepository _r;
        private readonly IMapper _m;
       public UpdatePatientHandler(IPatientRepository r, IMapper m)
        { 
            _r = r;
            _m = m; 
        }
        public async Task<SecResponse> Handle(UpdatePatientCommand c, CancellationToken ct)
        {
            SecResponse response;
            var e = await _r.GetByIdAsync(c.Id, ct);
            if (e is null)
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<bool>
                {
                    TypeMessage = MessageType.Error,
                    Message = "No se obtuvo paciente",
                    Payload = false
                });
            }
            else
            {
                _m.Map(c.Dto, e);
                var up = await _r.UpdateAsync(e, ct);
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<bool>
                {
                    Code = 200,
                    TypeMessage = MessageType.Success,
                    Message = "Paciente actualizado correctamente",
                    Payload = up
                });
            }
            return response;
        } 
    }
}
