using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Results.Users;
using Smbs.Domain;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Commands.Trainers
{
    public class CreateTrainerCommand : IRequest<IResult<DomainSuccess<UserResult>, DomainError>>
    {
        public string UserUserName { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string UserEmail { get; set; }
        public string UserPassword { get; set; }
    }
    public class CreateTrainerCommandValidator : AbstractValidator<CreateTrainerCommand>
    {
        public CreateTrainerCommandValidator()
        {
            RuleFor(x => x.UserUserName).NotEmpty().WithMessage("Username is required.");
            RuleFor(x => x.UserFirstName).NotEmpty().WithMessage("First name is required.");
            RuleFor(x => x.UserLastName).NotEmpty().WithMessage("Last name is required.");
            RuleFor(x => x.UserEmail).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
            RuleFor(x => x.UserPassword).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}
