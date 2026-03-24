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
    public class UpdateLandingPageCommandHandler(IRepository<LandingPage> repository) : IRequestHandler<UpdateLandingPageCommand, IResult<DomainSuccess<LandingPageResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<LandingPageResult>, DomainError>> Handle(UpdateLandingPageCommand request, CancellationToken cancellationToken)
        {
            var value =await repository.GetById(request.LandingPageId);
            if (value == null)
            {
                return Result.Fail<LandingPageResult>(DomainError.NotFound("Landing page not found"));
            }
            await repository.Update(new LandingPage
            {
                LandingPageId = request.LandingPageId,
                LandingPageDescription = request.LandingPageDescription,
                LandingPageTitle = request.LandingPageTitle
            });
            return Result.Success(DomainSuccess<LandingPageResult>.OK(new LandingPageResult
            {
                LandingPageDescription = request.LandingPageDescription,
                LandingPageTitle = request.LandingPageTitle
            }, "Updated successfully"));
        }
    }
}
