using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using CleanArchitecture.Domain.Entities.Patient;
using MediatR;
using System.Net;

namespace CleanArchitecture.Application.Features.Patients.Queries.GetPatients
{
    public sealed class GetPatientByIdHandler : IRequestHandler<GetPatientByIdQuery, SecResponse>
    { 
        private readonly IPatientRepository _r;
        public GetPatientByIdHandler(IPatientRepository r) => _r = r; 
        public async Task<SecResponse> Handle(GetPatientByIdQuery q, CancellationToken ct)
        { 
            SecResponse response;
            var e = await _r.GetByIdAsync(q.Id, ct);
            if (e is null)
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<Patient>
                {
                    TypeMessage = MessageType.Error,
                    Message = "No se obtuvo paciente",
                    Payload = e
                });
            }
            else
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<Patient>
                {
                    Code = 200,
                    TypeMessage = MessageType.Success,
                    Message = "Se obtuvo paciente correctamente",
                    Payload = e
                });
            }
            return response;
        }
    }
}
