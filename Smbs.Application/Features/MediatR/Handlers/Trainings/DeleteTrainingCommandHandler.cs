using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Trainings;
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
    public class DeleteTrainingCommandHandler(IRepository<Training> repository) : IRequestHandler<DeleteTrainingCommand, IResult<DomainSuccess<int>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<int>, DomainError>> Handle(DeleteTrainingCommand request, CancellationToken cancellationToken)
        {
            var result = await repository.GetById(request.Id);
            if (result == null)
            {
                return Result.Fail<int>(DomainError.NotFound("Cant be found"));
            }
            await repository.Delete(result);
            return Result.Success<int>(DomainSuccess<int>.OK(result.TrainingId, "Deleted successfully"));
        }
    }
}
