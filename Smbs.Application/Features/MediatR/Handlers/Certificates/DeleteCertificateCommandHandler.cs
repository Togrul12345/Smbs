using MediatR;
using Smbs.Application.Features.MediatR.Commands.Certificates;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Certificates
{
    public class DeleteCertificateCommandHandler(IRepository<Certificate> repository) : IRequestHandler<DeleteCertificateCommand, IResult<DomainSuccess<int>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<int>, DomainError>> Handle(DeleteCertificateCommand request, CancellationToken cancellationToken)
        {
            var result = await repository.GetById(request.Id);
            if (result == null)
            {
                return Result.Fail<int>(DomainError.NotFound("Cant be found"));
            }
            else
            {
                await repository.Delete(result);
                return Result.Success(DomainSuccess<int>.OK(request.Id, "Deleted successfully"));
            }
        }
    }
}
