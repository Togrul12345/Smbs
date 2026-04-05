using MediatR;
using Microsoft.AspNetCore.Hosting;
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
    public class CreateBlogCommandHandler : IRequestHandler<CreateBlogCommand, IResult<DomainSuccess<ResultBlogDto>, DomainError>>
    {
        private readonly IRepository<Blog> _repository;
        private readonly IWebHostEnvironment _env;

        public CreateBlogCommandHandler(IRepository<Blog> repository, IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<IResult<DomainSuccess<ResultBlogDto>, DomainError>> Handle(
            CreateBlogCommand request,
            CancellationToken cancellationToken)
        {
            // 🔴 1. Validation (basic)
            if (request.BlogImage == null || request.BlogImage.Length == 0)
                return Result.Fail<ResultBlogDto>(DomainError.BadRequest("BlogImage required"));

            // 🔴 2. Fayl adı yarat
            var fileName = Guid.NewGuid() + Path.GetExtension(request.BlogImage.FileName);

            // 🔴 3. Path qur
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads","blogs");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);

            // 🔴 4. File save et
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.BlogImage.CopyToAsync(stream, cancellationToken);
            }

            // 🔴 5. DB entity yarat
            var blog = new Blog
            {
                BlogTitle = request.BlogTitle,
                BlogDescription = request.BlogDescription,
                BlogImage = fileName,
                BlogResult=request.Result
               // DB-də yalnız ad saxlanılır
            };

            await _repository.Create(blog);

            // 🔴 6. Response DTO
            var dto = new ResultBlogDto
            {
                BlogId = blog.BlogId,
                BlogTitle = blog.BlogTitle,
                BlogDescription = blog.BlogDescription,
                 BlogImage= fileName,
                 Result = blog.BlogResult
            };

            return Result.Success(DomainSuccess<ResultBlogDto>.Created(dto, "Blog created"));
        }
    }
}
