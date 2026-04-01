using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smbs.Application.Features.MediatR.Commands.Students;
using Smbs.Application.Features.MediatR.Results.Students;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Students
{
    public class CreateStudentCommandHandler(IRepository<User> repository,IPasswordHasher<User> passwordHasher) : IRequestHandler<CreateStudentCommand, IResult<DomainSuccess<StudentResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<StudentResult>, DomainError>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                UserEmail = request.UserEmail,
                UserFirstName = request.UserFirstName,
                UserLastName = request.UserLastName,
                UserRoleId = 3,
                UserUserName = request.UserUserName
            };
            user.UserPasswordHash = passwordHasher.HashPassword(user, request.UserPasswordHash);
           await repository.Create(user);
            return Result.Success<StudentResult>(DomainSuccess<StudentResult>.Created(new StudentResult
            {
                UserEmail = user.UserEmail,
                UserFirstName = user.UserFirstName,
                UserLastName = user.UserLastName,
                UserPasswordHash = user.UserPasswordHash,
                UserUserName = user.UserUserName


            }, "Created successfully"));
        }
    }
}
