using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Blogs;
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
    public class DeleteBlogCommandHandler(IRepository<Blog> repository) : IRequestHandler<DeleteBlogCommand, IResult<DomainSuccess<int>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<int>, DomainError>> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            var blog=await repository.GetById(request.Id);
            if(blog == null)
            {
                return Result.Fail<int>(DomainError.NotFound("Blog not found"));
            }
          await  repository.Delete(blog);
            return Result.Success(DomainSuccess<int>.OK(request.Id, "Deleted successfully"));
        }
    }
}
