using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using CleanArchitecture.Domain.Entities.Patient;
using MediatR;
using System.Net;

namespace CleanArchitecture.Application.Features.Patients.Queries.GetPatientsPaged
{
    public sealed class GetPatientsPagedHandler : IRequestHandler<GetPatientsPagedQuery, SecResponse>
    { 
        private readonly IPatientRepository _r; 
        public GetPatientsPagedHandler(IPatientRepository r) => _r = r; 
        public async Task<SecResponse> Handle(GetPatientsPagedQuery q, CancellationToken ct)
        {
            SecResponse response;
            var e = await _r.GetPagedAsync(q.Page, q.PageSize, q.Search, ct);
            if (e is null)
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<IReadOnlyList<Patient>>
                {
                    Code = 200,
                    TypeMessage = MessageType.Error,
                    Message = "No se obtuvo regsitros",
                    Payload = e
                });
            }
            else
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<IReadOnlyList<Patient>>
                {
                    Code = 200,
                    TypeMessage = MessageType.Success,
                    Message = "Se obtuvo registros correctamente",
                    Payload = e
                });
            }
            return response;
        }
    }

}
