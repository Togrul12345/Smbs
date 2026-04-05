using MediatR;
using Microsoft.AspNetCore.Hosting;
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
    public class UpdateAboutUsCommandHandler : IRequestHandler<UpdateAboutUsCommand, IResult<DomainSuccess<UpdateAboutUsResult>, DomainError>>
    {
        private readonly IRepository<Smbs.Domain.Entities.AboutUs> _repository;
        private readonly IWebHostEnvironment _env;

        public UpdateAboutUsCommandHandler(IRepository<Smbs.Domain.Entities.AboutUs> repository, IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<IResult<DomainSuccess<UpdateAboutUsResult>, DomainError>> Handle(UpdateAboutUsCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Mövcud record-u tap
            var aboutUs = await _repository.GetById(request.AboutUsId);
            if (aboutUs == null)
                return Result.Fail<UpdateAboutUsResult>(DomainError.NotFound("AboutUs not found"));

            // 2️⃣ Əgər yeni image varsa, köhnəsini sil və yenisini yaz
            if (request.Image != null && request.Image.Length > 0)
            {
                if (!string.IsNullOrEmpty(aboutUs.AboutUsImage))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "uploads", "aboutus", aboutUs.AboutUsImage);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

                var fileName = Guid.NewGuid() + Path.GetExtension(request.Image.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "aboutus");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Image.CopyToAsync(stream, cancellationToken);
                }

                aboutUs.AboutUsImage = fileName;
            }

            // 3️⃣ Digər fields update
            aboutUs.AboutUsTitle = request.AboutUsTitle;
            aboutUs.AboutUsContent = request.AboutUsContent;

            // 4️⃣ DB update
            await _repository.Update(aboutUs);

            // 5️⃣ Response DTO
            var dto = new UpdateAboutUsResult
            {AboutUsId = aboutUs.AboutUsId,
                Title = aboutUs.AboutUsTitle,
                Content = aboutUs.AboutUsContent,
                Image = aboutUs.AboutUsImage
            };

            return Result.Success(DomainSuccess<UpdateAboutUsResult>.OK(dto, "AboutUs updated"));
        }
    }
}
