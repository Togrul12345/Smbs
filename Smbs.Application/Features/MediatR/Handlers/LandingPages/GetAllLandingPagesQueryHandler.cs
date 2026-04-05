using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Queries.LandingPages;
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
    public class GetAllLandingPagesQueryHandler(IRepository<LandingPage> repository) : IRequestHandler<GetAllLandingPagesQuery, IResult<DomainSuccess<List<LandingPageResult>>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<List<LandingPageResult>>, DomainError>> Handle(GetAllLandingPagesQuery request, CancellationToken cancellationToken)
        {
            var values =await repository.GetAll();
            if (values == null)
            {
                return Result.Fail<List<LandingPageResult>>(DomainError.NotFound("Result not found"));
            }
            return Result.Success(DomainSuccess<List<LandingPageResult>>.OK(values.Select(a => new LandingPageResult
            {
                LandingPageId = a.LandingPageId,
                LandingPageButton = a.LandingPageButton,
                LandingPageDescription = a.LandingPageDescription,
                LandingPageTitle = a.LandingPageTitle
            }).ToList(), "found successfully"));
        }
    }
}
