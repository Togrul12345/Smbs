using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smbs.Application.Features.MediatR.Commands.Trainers;
using Smbs.Application.Features.MediatR.Results.Trainers;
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
    public class UpdateTrainerCommandHandler
    : IRequestHandler<UpdateTrainerCommand, IResult<DomainSuccess<TrainerResult>, DomainError>>
    {
        private readonly IRepository<Trainer> _trainerRepository;

        public UpdateTrainerCommandHandler(IRepository<Trainer> trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IResult<DomainSuccess<TrainerResult>, DomainError>> Handle(
            UpdateTrainerCommand request,
            CancellationToken cancellationToken)
        {
            // ✅ 1. Trainer tap
            var trainer = await _trainerRepository.GetById(request.TrainerId);

            if (trainer == null)
                return Result.Fail<TrainerResult>(DomainError.NotFound("Trainer not found"));

            string imageUrl = trainer.TrainerImgUrl;

            // ✅ 2. Yeni şəkil gəlibsə
            if (request.TrainerImgUrl != null && request.TrainerImgUrl.Length > 0)
            {
                var extension = Path.GetExtension(request.TrainerImgUrl.FileName);
                var fileName = Guid.NewGuid() + extension;

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/trainers");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, fileName);

                // 🔥 Köhnə şəkili sil
                if (!string.IsNullOrEmpty(trainer.TrainerImgUrl))
                {
                    var oldImagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        trainer.TrainerImgUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
                    );

                    if (File.Exists(oldImagePath))
                        File.Delete(oldImagePath);
                }

                // 🔥 Yeni şəkili yaz
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await request.TrainerImgUrl.CopyToAsync(stream, cancellationToken);
                }

                imageUrl = "/uploads/trainers/" + fileName;
            }

            // ✅ 3. Update et
            trainer.TrainerNameAndSurname = request.TrainerNameAndSurname;
            trainer.TrainerDescription = request.TrainerDescription;
            trainer.TrainerTrainingVideoUrl = request.TrainerTrainingVideoUrl;
            trainer.TrainerImgUrl = imageUrl;

            await _trainerRepository.Update(trainer);

            // ✅ 4. Result
            var result = new TrainerResult
            {
                TrainerId = trainer.TrainerId,
                TrainerNameAndSurname = trainer.TrainerNameAndSurname,
                TrainerDescription = trainer.TrainerDescription,
                TrainerTrainingVideoUrl = trainer.TrainerTrainingVideoUrl,
                TrainerImgUrl = trainer.TrainerImgUrl
            };

            return Result.Success(DomainSuccess<TrainerResult>.OK(result));
        }
    }
}
