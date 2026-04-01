using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Results.Users;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Commands.Students
{
    public class UpdateStudentCommand(IRepository<User> repository):IRequest<IResult<DomainSuccess<UserResult>,DomainError>>
    {
        public int UserId { get; set; }
        public string UserUserName { get; set; }
        public string UserFirstName { get; set; }
        public string UserLastName { get; set; }
        public string UserEmail { get; set; }
        public string UserPasswordHash { get; set; }
    }
    public class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
    {
        public UpdateStudentCommandValidator()
        {
            RuleFor(x => x.UserUserName).NotEmpty().WithMessage("Username is required.");
            RuleFor(x => x.UserFirstName).NotEmpty().WithMessage("First name is required.");
            RuleFor(x => x.UserLastName).NotEmpty().WithMessage("Last name is required.");
            RuleFor(x => x.UserEmail).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
            RuleFor(x => x.UserPasswordHash).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
        }
    }
}
