using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Queries.Trainers;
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
    public class GetByIdTrainerQueryHandler(IRepository<User> repository) : IRequestHandler<GetByIdTrainerQuery, IResult<DomainSuccess<UserResult>, DomainError
        >>
    {
        public async Task<IResult<DomainSuccess<UserResult>, DomainError>> Handle(GetByIdTrainerQuery request, CancellationToken cancellationToken)
        {
            var value =await repository.GetById(request.Id);
            if (value == null)
            {
                return Result.Fail<UserResult>(DomainError.NotFound("No trainer found with this id"));
            }
            return Result.Success(DomainSuccess<UserResult>.OK(new UserResult
            {
                UserEmail = value.UserEmail,
                UserFirstName = value.UserFirstName,
                UserLastName = value.UserLastName,
                UserPasswordHash = value.UserPasswordHash,
                UserUserName = value.UserUserName
            }, "Trainer retrieved successfully"));
        }
    }
}
