using MediatR;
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
    public class CreateAboutUsCommandHandler(IRepository<Smbs.Domain.Entities.AboutUs> _repository) : IRequestHandler<CreateAboutUsCommand, IResult<DomainSuccess<CreateAboutUsResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<CreateAboutUsResult>, DomainError>> Handle(CreateAboutUsCommand request, CancellationToken cancellationToken)
        {
            await _repository.Create(new Smbs.Domain.Entities.AboutUs
            {
                AboutUsContent = request.Content,
                AboutUsTitle = request.Title
            });
            var dto = new CreateAboutUsResult { Content = request.Content, Title = request.Title };
            return Result.Success(DomainSuccess<CreateAboutUsResult>.Created(dto, "Created"));
        }
    }
}
