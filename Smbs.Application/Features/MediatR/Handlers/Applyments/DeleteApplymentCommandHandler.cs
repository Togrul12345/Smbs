using MediatR;
using Smbs.Application.Features.MediatR.Commands.Applyments;
using Smbs.Application.Features.MediatR.Results.Applyments;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;


namespace Smbs.Application.Features.MediatR.Handlers.Applyments
{
    public class DeleteApplymentCommandHandler : IRequestHandler<DeleteApplymentCommand, DeleteApplymentResult>
    {
        private readonly IRepository<Applyment> _repository;

        public DeleteApplymentCommandHandler(IRepository<Applyment> repository)
        {
            _repository = repository;
        }

        public async Task<DeleteApplymentResult> Handle(DeleteApplymentCommand request, CancellationToken cancellationToken)
        {
            var applyment = await _repository.GetById(request.Id);
            if (applyment == null)
            {
                return new DeleteApplymentResult { Success = false, Message = "Applyment not found" };
            }

            await _repository.Delete(applyment);
            return new DeleteApplymentResult { Success = true };
        }
    }
}
