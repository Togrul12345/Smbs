using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Blogs;
using Smbs.Application.Features.MediatR.Results.Blogs;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Blogs
{
    public class CreateBlogCommandHandler(IRepository<Blog> repository) : IRequestHandler<CreateBlogCommand, IResult<DomainSuccess<ResultBlogDto>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<ResultBlogDto>, DomainError>> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
           await repository.Create(new Blog
            {
                BlogTitle = request.BlogTitle,
                BlogDescription = request.BlogDescription
            });
            return Result.Success(DomainSuccess<ResultBlogDto>.Created(new ResultBlogDto
            {
                BlogTitle = request.BlogTitle,
                BlogDescription = request.BlogDescription
            }, "Created successfully"));
        }
    }
}
