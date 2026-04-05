using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.SocialMedias;
using Smbs.Application.Features.MediatR.Results.SocialMedias;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.SocialMedias
{
    public class UpdateSocialMediaCommandHandler(IRepository<SocialMedia> repository) : IRequestHandler<UpdateSocialMediaCommand, IResult<DomainSuccess<SocialMediaResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<SocialMediaResult>, DomainError>> Handle(UpdateSocialMediaCommand request, CancellationToken cancellationToken)
        {
            var result = await repository.GetById(request.SocialMediaId);
            if (result == null)
            {
                return Result.Fail<SocialMediaResult>(DomainError.NotFound("Social media not found."));
            }
            else
            {
                result.SocialMediaName = request.SocialMediaName;
                result.SocialMediaIcon = request.SocialMediaIcon;
                await repository.Update(result);
                return Result.Success(DomainSuccess<SocialMediaResult>.OK(new SocialMediaResult
                {
                    SocialMediaId = request.SocialMediaId,

                    SocialMediaName = request.SocialMediaName,
                    SocialMediaIcon = request.SocialMediaIcon
                }));
            }
        }
    }
}
