using MediatR;
using Smbs.Application.Features.MediatR.Commands.Advice;
using Smbs.Application.Features.MediatR.Results.Advice;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System.Threading;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Advice
{
    public class UpdateAdviceCommandHandler : IRequestHandler<UpdateAdviceCommand, IResult<DomainSuccess<CreateAdviceResult>, DomainError>>
    {
        private readonly IRepository<Smbs.Domain.Entities.Advice> _repository;

        public UpdateAdviceCommandHandler(IRepository<Smbs.Domain.Entities.Advice> repository)
        {
            _repository = repository;
        }

        public async Task<IResult<DomainSuccess<CreateAdviceResult>, DomainError>> Handle(UpdateAdviceCommand request, CancellationToken cancellationToken)
        {
            var advice = await _repository.GetById(request.AdviceId);
            if (advice == null)
            {
                return Result.Fail<CreateAdviceResult>(
                    DomainError.NotFound("Advice not found."));
            }

            advice.AdviceTitle = request.AdviceTitle;
            advice.AdviceDescription = request.AdviceDescription;
            advice.AdviceContent = request.AdviceContent;
            advice.AdviceCreated = request.AdviceCreated;
            advice.AdviceDuration = request.AdviceDuration;

            await _repository.Update(advice);

            return Result.Success(DomainSuccess<CreateAdviceResult>.OK(new CreateAdviceResult
            {
              AdviceId = request.AdviceId,
                AdviceTitle = advice.AdviceTitle,
                AdviceDescription = advice.AdviceDescription,
                AdviceContent = advice.AdviceContent,
                AdviceCreated = advice.AdviceCreated,
                AdviceDuration = advice.AdviceDuration
            }, "Advice updated successfully."));
        }
    }
}
