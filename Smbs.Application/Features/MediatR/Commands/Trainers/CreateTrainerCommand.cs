using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Results.Trainers;
using Smbs.Application.Features.MediatR.Results.Users;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Commands.Trainers
{
    public class CreateTrainerCommand : IRequest<IResult<DomainSuccess<TrainerResult>, DomainError>>
    {
        public string TrainerNameAndSurname { get; set; }
        public string TrainerDescription { get; set; }
        public string TrainerTrainingVideoUrl { get; set; }
        public IFormFile TrainerImgUrl { get; set; }

    }
    public class CreateTrainerCommandValidator : AbstractValidator<CreateTrainerCommand>
    {
        public CreateTrainerCommandValidator()
        {

            RuleFor(x => x.TrainerNameAndSurname)
                .NotEmpty().WithMessage("Trainer name and surname is required.")
                .MaximumLength(100).WithMessage("Trainer name and surname must not exceed 100 characters.");
            RuleFor(x => x.TrainerDescription).NotEmpty().WithMessage("Trainer description is required.")
                .MaximumLength(500).WithMessage("Trainer description must not exceed 500 characters.");
            RuleFor(x => x.TrainerTrainingVideoUrl).NotEmpty().WithMessage("Trainer training video URL is required.")
                .MaximumLength(200).WithMessage("Trainer training video URL must not exceed 200 characters.");
     
        }
    }
}
