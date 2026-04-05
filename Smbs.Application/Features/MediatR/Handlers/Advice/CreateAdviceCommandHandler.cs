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
    public class CreateAdviceCommandHandler : IRequestHandler<CreateAdviceCommand, IResult<DomainSuccess<CreateAdviceResult>, DomainError>>
    {
        private readonly IRepository<Smbs.Domain.Entities.Advice> _repository;

        public CreateAdviceCommandHandler(IRepository<Smbs.Domain.Entities.Advice> repository)
        {
            _repository = repository;
        }

        public async Task<IResult<DomainSuccess<CreateAdviceResult>, DomainError>> Handle(CreateAdviceCommand request, CancellationToken cancellationToken)
        {
            var advice = new Smbs.Domain.Entities.Advice
            {
                AdviceTitle = request.AdviceTitle,
                AdviceDescription = request.AdviceDescription,
                AdviceContent = request.AdviceContent,
                AdviceCreated = request.AdviceCreated,
                AdviceDuration = request.AdviceDuration
            };

            await _repository.Create(advice);

            var result = new CreateAdviceResult
            {
                AdviceId = advice.AdviceId,
                AdviceTitle = advice.AdviceTitle,
                AdviceDescription = advice.AdviceDescription,
                AdviceContent = advice.AdviceContent,
                AdviceCreated = advice.AdviceCreated,
                AdviceDuration = advice.AdviceDuration
            };

            return Result.Success<CreateAdviceResult>(DomainSuccess<CreateAdviceResult>.Created(result,"Created"));
        }
    }
}
