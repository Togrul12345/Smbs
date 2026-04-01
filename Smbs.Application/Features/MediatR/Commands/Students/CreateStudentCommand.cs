using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Trainers;
using Smbs.Application.Features.MediatR.Results.Students;
using Smbs.Domain;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Commands.Students
{
    public class CreateStudentCommand:IRequest<IResult<DomainSuccess<StudentResult>,DomainError>>
    {
        public string UserUserName { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string UserEmail { get; set; }
        public string UserPasswordHash { get; set; }
    }
    public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentCommandValidator()
        {
            RuleFor(x => x.UserUserName).NotEmpty().WithMessage("Username is required.");
            RuleFor(x => x.UserFirstName).NotEmpty().WithMessage("First name is required.");
            RuleFor(x => x.UserLastName).NotEmpty().WithMessage("Last name is required.");
            RuleFor(x => x.UserEmail).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
            RuleFor(x => x.UserPasswordHash).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}
