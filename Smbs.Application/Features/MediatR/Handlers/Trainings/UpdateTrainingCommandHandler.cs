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
    public class UpdateTrainingCommandHandler(IRepository<Training> repository) : IRequestHandler<UpdateTrainingCommand, IResult<DomainSuccess<TrainingResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<TrainingResult>, DomainError>> Handle(UpdateTrainingCommand request, CancellationToken cancellationToken)
        {
            var result = await repository.GetById(request.TrainingId);
            if (result == null)
            {
                return Result.Fail<TrainingResult>(DomainError.NotFound("Training not found."));
            }
            else
            {
                result.TrainingDuration = request.TrainingDuration;
                result.TrainingDescription = request.TrainingDescription;
                result.TrainingLanguage = request.TrainingLanguage;
                result.TrainingAddress = request.TrainingAddress;
                result.TrainingAbout = request.TrainingAbout;
                result.TrainingCoveredTopics = request.TrainingCoveredTopics;
                result.TrainingGroupSize = request.TrainingGroupSize;
                result.TrainingSchedule = request.TrainingSchedule;
                result.TrainingTitle = request.TrainingTitle;
                result.TrainingType = request.TrainingType;
                result.TrainingWorkOpportunity = request.TrainingWorkOpportunity;
                await repository.Update(result);
                return Result.Success(DomainSuccess<TrainingResult>.OK(new TrainingResult
                {
                    TrainingWorkOpportunity = request.TrainingWorkOpportunity,
                    TrainingType = request.TrainingType,
                    TrainingTitle = request.TrainingTitle,
                    TrainingSchedule = request.TrainingSchedule,
                    TrainingGroupSize = request.TrainingGroupSize,
                    TrainingCoveredTopics = request.TrainingCoveredTopics,
                    TrainingAbout = request.TrainingAbout,
                    TrainingAddress = request.TrainingAddress,
                    TrainingLanguage = request.TrainingLanguage,
                    TrainingDescription = request.TrainingDescription,
                    TrainingDuration = request.TrainingDuration,
                }));
            }
        }
    }
}
