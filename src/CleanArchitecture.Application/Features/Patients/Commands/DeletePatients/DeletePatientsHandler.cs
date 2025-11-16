using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using MediatR;
using System.Net;

namespace CleanArchitecture.Application.Features.Patients.Commands.DeletePatients
{

    public sealed class DeletePatientHandler : IRequestHandler<DeletePatientCommand, SecResponse>
    { 
        private readonly IPatientRepository _r; 
        public DeletePatientHandler(IPatientRepository r) => _r = r; 
        public async Task<SecResponse> Handle(DeletePatientCommand c, CancellationToken ct)
        {
            SecResponse response;
            var result = await _r.DeleteAsync(c.Id, ct);
            if (result)
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<bool>
                {
                    Code = 200,
                    TypeMessage = MessageType.Success,
                    Message = "Paciente eliminado correctamente",
                    Payload = result
                });
            }
            else
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<bool>
                {
                    TypeMessage = MessageType.Error,
                    Message = "No se pudo eliminar paciente",
                    Payload = result
                });
            }
            return response;
        }
    }

}
