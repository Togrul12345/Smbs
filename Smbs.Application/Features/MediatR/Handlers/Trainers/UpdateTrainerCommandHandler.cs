using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smbs.Application.Features.MediatR.Commands.Trainers;
using Smbs.Application.Features.MediatR.Results.Users;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Trainers
{
    public class UpdateTrainerCommandHandler : IRequestHandler<UpdateTrainerCommand, IResult<DomainSuccess<UserResult>, DomainError>>
    {
        private readonly IRepository<User> _repository;
        private readonly IWebHostEnvironment _env;

        public UpdateTrainerCommandHandler(IRepository<User> repository, IWebHostEnvironment env)
        {
            _repository = repository;
            _env = env;
        }

        public async Task<IResult<DomainSuccess<UserResult>, DomainError>> Handle(UpdateTrainerCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Mövcud trainer-i tap
            var user = await _repository.GetById(request.UserId);
            if (user == null)
                return Result.Fail<UserResult>(DomainError.NotFound("Trainer not found"));

            // 2️⃣ Yeni image varsa, köhnəsini sil və yenisini yaz
            if (request.UserImage != null && request.UserImage.Length > 0)
            {
                // Köhnə faylı sil
                if (!string.IsNullOrEmpty(user.UserImage))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "uploads", "trainers", user.UserImage);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

                // Yeni faylı yaz
                var fileName = Guid.NewGuid() + Path.GetExtension(request.UserImage.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "trainers");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.UserImage.CopyToAsync(stream, cancellationToken);
                }

                user.UserImage = fileName;
            }

            // 3️⃣ Digər field-ları update et
            user.UserUserName = request.UserUserName;
            user.UserFirstName = request.UserFirstName;
            user.UserLastName = request.UserLastName;
            user.UserEmail = request.UserEmail;
            user.UserPasswordHash = request.UserPasswordHash; // əgər hash varsa, əvvəlcə hash et

            // 4️⃣ DB update
            await _repository.Update(user);

            // 5️⃣ Response DTO
            var dto = new UserResult
            {
                UserUserName = user.UserUserName,
                UserFirstName = user.UserFirstName,
                UserLastName = user.UserLastName,
                UserEmail = user.UserEmail,
                UserImage = user.UserImage
            };

            return Result.Success(DomainSuccess<UserResult>.OK(dto, "Trainer updated"));
        }
    }
}
