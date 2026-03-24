using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.LandingPages;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.LandingPages
{
    public class DeleteLandingPageQueryHandler(IRepository<LandingPage> repository) : IRequestHandler<DeleteLandingPageCommand, IResult<DomainSuccess<int>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<int>, DomainError>> Handle(DeleteLandingPageCommand request, CancellationToken cancellationToken)
        {
            var value=await repository.GetById(request.Id);
            if (value == null)
            {
                return Result.Fail<int>(DomainError.NotFound("Landing page not found"));
            }
            await repository.Delete(value);
            return Result.Success(DomainSuccess<int>.OK(value.LandingPageId, "deleted"));
        }
    }
}
