using AutoMapper;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Base;
using CleanArchitecture.Domain.Entities.Patient;
using MediatR;
using System.Net;

namespace CleanArchitecture.Application.Features.Patients.Commands.CreatePatients
{

    public sealed class CreatePatientHandler
        : IRequestHandler<CreatePatientCommand, SecResponse>
    {
        private readonly IPatientRepository _repo;
        private readonly IMapper _mapper;

        public CreatePatientHandler(IPatientRepository repo, IMapper mapper)
        { _repo = repo; _mapper = mapper; }

        public async Task<SecResponse> Handle(CreatePatientCommand c, CancellationToken ct)
        {
            SecResponse response;
            var id = await _repo.CreateAsync(_mapper.Map<Patient>(c.Dto), ct);
            if (id > 0)
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<int>
                {
                    Code = 200,
                    TypeMessage = MessageType.Success,
                    Message = "Paciente creado correctamente",
                    Payload = id
                });
            }
            else
            {
                response = new SecResponse(HttpStatusCode.OK, new BaseResponse<int>
                {
                    TypeMessage = MessageType.Error,
                    Message = "No se pudo crear paciente",
                    Payload = id
                });
            }
            return response;
        }
    }
}
