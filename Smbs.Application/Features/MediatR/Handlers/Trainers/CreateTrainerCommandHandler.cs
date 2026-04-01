using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Smbs.Application.Features.MediatR.Commands.Trainers;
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

namespace Smbs.Application.Features.MediatR.Handlers.Trainers
{
    public class CreateTrainerCommandHandler(IRepository<User> repository, IPasswordHasher<User> hasher) : IRequestHandler<CreateTrainerCommand, IResult<DomainSuccess<UserResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<UserResult>, DomainError>> Handle(CreateTrainerCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                UserEmail = request.UserEmail,
                UserFirstName = request.UserFirstName,
                UserLastName = request.UserLastName,

                UserRoleId = 2,
                UserUserName = request.UserUserName
            };
            user.UserPasswordHash=hasher.HashPassword(user, request.UserPassword);
           await repository.Create(user);
            return Result.Success<UserResult>(DomainSuccess<UserResult>.Created(new UserResult
            {
                UserEmail = user.UserEmail,
                UserFirstName = user.UserFirstName,
                UserLastName = user.UserLastName,
                UserPasswordHash = user.UserPasswordHash,
                UserUserName = user.UserUserName,
                UserRoleId = user.UserRoleId
            }, "Created successfully"));
        }
    }
}
