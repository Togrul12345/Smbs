using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.AboutUs;
using Smbs.Application.Features.MediatR.Results.AboutUs;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.AboutUs
{
    public class UpdateAboutUsCommandHandler(IRepository<Smbs.Domain.Entities.AboutUs> repository) : IRequestHandler<UpdateAboutUsCommand, IResult<DomainSuccess<UpdateAboutUsResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<UpdateAboutUsResult>, DomainError>> Handle(UpdateAboutUsCommand request, CancellationToken cancellationToken)
        {
           await repository.Update(new Smbs.Domain.Entities.AboutUs
            {
                AboutUsId = request.AboutUsId,
                AboutUsTitle = request.AboutUsTitle,
                AboutUsContent = request.AboutUsContent
            });
            return Result.Success(DomainSuccess<UpdateAboutUsResult>.OK(new UpdateAboutUsResult
            {
                AboutUsId = request.AboutUsId,
                Title = request.AboutUsTitle,
                Content = request.AboutUsContent
            }, "About Us updated successfully."));
        }
    }
}
