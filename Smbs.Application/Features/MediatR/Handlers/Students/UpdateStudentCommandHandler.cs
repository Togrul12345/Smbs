using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smbs.Application.Features.MediatR.Commands.Students;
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

namespace Smbs.Application.Features.MediatR.Handlers.Students
{
    public class UpdateStudentCommandHandler(IRepository<User> repository,IPasswordHasher<User> hasher) : IRequestHandler<UpdateStudentCommand, IResult<DomainSuccess<UserResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<UserResult>, DomainError>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var user =await repository.GetById(request.UserId);
            if (user == null)
            {
                return Result.Fail<UserResult>(DomainError.NotFound("Cant be found in this id"));
            }
            user.UserFirstName = request.UserFirstName;
            user.UserLastName = request.UserLastName;
            user.UserUserName = request.UserUserName;
            user.UserEmail = request.UserEmail;
            user.UserPasswordHash = hasher.HashPassword(user, request.UserPasswordHash);
            user.UserId = request.UserId;
           await repository.Update(user);
            return Result.Success(DomainSuccess<UserResult>.OK(new UserResult
            {
                UserEmail = user.UserEmail,
                UserFirstName = user.UserFirstName,
                UserLastName = user.UserLastName,
                UserPasswordHash = user.UserPasswordHash,
                UserUserName = user.UserUserName
            }));

        }
    }
}
