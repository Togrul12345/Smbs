using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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
    public class CreateTrainerCommandHandler
        : IRequestHandler<CreateTrainerCommand, IResult<DomainSuccess<TrainerResult>, DomainError>>
    {
        private readonly IRepository<Trainer> _trainerRepository;

        public CreateTrainerCommandHandler(IRepository<Trainer> trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IResult<DomainSuccess<TrainerResult>, DomainError>> Handle(
            CreateTrainerCommand request,
            CancellationToken cancellationToken)
        {
            string imageUrl = null;

            // ✅ FILE UPLOAD
            if (request.TrainerImgUrl != null && request.TrainerImgUrl.Length > 0)
            {
                var extension = Path.GetExtension(request.TrainerImgUrl.FileName);
                var fileName = Guid.NewGuid() + extension;

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/trainers");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await request.TrainerImgUrl.CopyToAsync(stream, cancellationToken);
                }

                imageUrl = "/uploads/trainers/" + fileName;
            }

            // ✅ ENTITY CREATE
            var trainer = new Trainer
            {
                TrainerNameAndSurname = request.TrainerNameAndSurname,
                TrainerDescription = request.TrainerDescription,
                TrainerTrainingVideoUrl = request.TrainerTrainingVideoUrl,
                TrainerImgUrl = imageUrl
            };

            await _trainerRepository.Create(trainer);

            // ✅ RESULT
            var result = new TrainerResult
            {
                TrainerId = trainer.TrainerId,
                TrainerNameAndSurname = trainer.TrainerNameAndSurname,
                TrainerDescription = trainer.TrainerDescription,
                TrainerTrainingVideoUrl = trainer.TrainerTrainingVideoUrl,
                TrainerImgUrl = trainer.TrainerImgUrl
            };

            return Result.Success(DomainSuccess<TrainerResult>.Created(result));
        }
    }
}
