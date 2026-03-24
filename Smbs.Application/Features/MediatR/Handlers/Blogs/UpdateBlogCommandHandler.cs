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
    public class UpdateBlogCommandHandler(IRepository<Blog> repository) : IRequestHandler<UpdateBlogCommand, IResult<DomainSuccess<ResultBlogDto>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<ResultBlogDto>, DomainError>> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            var blog=await repository.GetById(request.BlogId);
            if (blog == null)
            {
                return Result.Fail<ResultBlogDto>(DomainError.NotFound("Blog not found"));
            }
            blog.BlogDescription = request.BlogDescription;
            blog.BlogTitle=request.BlogTitle;
            await repository.Update(blog);
            return Result.Success(DomainSuccess<ResultBlogDto>.OK(new ResultBlogDto
            {
                BlogTitle = request.BlogTitle,
                BlogDescription = request.BlogDescription
            }, "Updated successfully"));
        }
    }
}
