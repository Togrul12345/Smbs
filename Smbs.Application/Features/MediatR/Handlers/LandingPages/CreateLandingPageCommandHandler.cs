using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.LandingPages;
using Smbs.Application.Features.MediatR.Results.LandingPages;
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
    public class CreateLandingPageCommandHandler(IRepository<LandingPage> repository) : IRequestHandler<CreateLandingPageCommand, IResult<DomainSuccess<LandingPageResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<LandingPageResult>, DomainError>> Handle(CreateLandingPageCommand request, CancellationToken cancellationToken)
        {
            await repository.Create(new LandingPage
            {
                LandingPageTitle = request.LandingPageTitle,
                LandingPageDescription = request.LandingPageDescription,
                LandingPageButton = request.LandingPageButton,
            });
            return Result.Success(DomainSuccess<LandingPageResult>.Created(new LandingPageResult
            {
                LandingPageTitle = request.LandingPageTitle,
                LandingPageDescription = request.LandingPageDescription,
                LandingPageButton = request.LandingPageButton,
            }, "Created successfully"));
        }
    }
}
