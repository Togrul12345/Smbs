using MediatR;
using Smbs.Application.Features.MediatR.Results.Applyments;

namespace Smbs.Application.Features.MediatR.Commands.Applyments
{
    public class DeleteApplymentCommand : IRequest<DeleteApplymentResult>
    {
        public int Id { get; set; }

        public DeleteApplymentCommand(int id)
        {
            Id = id;
        }
    }
}
