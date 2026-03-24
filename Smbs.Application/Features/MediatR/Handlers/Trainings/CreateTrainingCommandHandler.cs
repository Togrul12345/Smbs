using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Trainings;
using Smbs.Application.Features.MediatR.Results.Trainings;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Trainings
{
    public class CreateTrainingCommandHandler(IRepository<Training> repository) : IRequestHandler<CreateTrainingCommand, IResult<DomainSuccess<TrainingResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<TrainingResult>, DomainError>> Handle(CreateTrainingCommand request, CancellationToken cancellationToken)
        {
            await repository.Create(new Training
            {
                TrainingAbout = request.TrainingAbout,
                TrainingAddress = request.TrainingAddress,
                TrainingCoveredTopics = request.TrainingCoveredTopics,
                TrainingDescription = request.TrainingDescription,
                TrainingDuration = request.TrainingDuration,
                TrainingGroupSize = request.TrainingGroupSize,
                TrainingLanguage = request.TrainingLanguage,
                TrainingSchedule = request.TrainingSchedule,
                TrainingTitle = request.TrainingTitle,
                TrainingType = request.TrainingType,
                TrainingWorkOpportunity = request.TrainingWorkOpportunity
            });
            return Result.Success(DomainSuccess<TrainingResult>.OK(new TrainingResult
            {
                TrainingAbout = request.TrainingAbout,
                TrainingAddress = request.TrainingAddress,
                TrainingCoveredTopics = request.TrainingCoveredTopics,
                TrainingDescription = request.TrainingDescription,
                TrainingDuration = request.TrainingDuration,
                TrainingGroupSize = request.TrainingGroupSize,
                TrainingLanguage = request.TrainingLanguage,
                TrainingSchedule = request.TrainingSchedule,
                TrainingTitle = request.TrainingTitle,
                TrainingType = request.TrainingType,
                TrainingWorkOpportunity = request.TrainingWorkOpportunity
            }));
        }
    }
}
