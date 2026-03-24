using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.AboutUs;
using Smbs.Domain;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.AboutUs
{
    public class DeleteAboutUsCommandHandler(IRepository<Smbs.Domain.Entities.AboutUs> repository) : IRequestHandler<DeleteAboutUsCommand, IResult<DomainSuccess<int>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<int>, DomainError>> Handle(DeleteAboutUsCommand request, CancellationToken cancellationToken)
        {
            var value = await repository.GetById(request.Id);
            if (value == null)
            {
                return Result.Fail<int>(DomainError.NotFound($"AboutUs with id {request.Id} not found."));
            }
            await repository.Delete(value);
            return Result.Success<int>(DomainSuccess<int>.OK(request.Id, "deleted successfully"));
        }
    }
}
