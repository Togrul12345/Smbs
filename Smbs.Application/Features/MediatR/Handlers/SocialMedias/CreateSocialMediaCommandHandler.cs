using MediatR;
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
    public class CreateSocialMediaCommandHandler(IRepository<SocialMedia> repository) : IRequestHandler<CreateSocialMediaCommand, IResult<DomainSuccess<SocialMediaResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<SocialMediaResult>, DomainError>> Handle(CreateSocialMediaCommand request, CancellationToken cancellationToken)
        {
            var media = new SocialMedia
            {
                SocialMediaName = request.SocialMediaName,
                SocialMediaIcon = request.SocialMediaIcon
            };
            await repository.Create(media);
            return  Result.Success(DomainSuccess<SocialMediaResult>.OK(new SocialMediaResult
            {
                SocialMediaId = media.SocialMediaId,
                SocialMediaName = request.SocialMediaName,
                SocialMediaIcon = request.SocialMediaIcon
            }));
        }
    }
}
