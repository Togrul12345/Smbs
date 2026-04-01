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
    public class GetAllTrainersQueryHandler(IRepository<User> repository) : IRequestHandler<GetAllTrainersQuery, IResult<DomainSuccess<List<UserResult>>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<List<UserResult>>, DomainError>> Handle(GetAllTrainersQuery request, CancellationToken cancellationToken)
        {
            var result =await repository.GetAll();
            if (result == null)
            {
                return Result.Fail<List<UserResult>>(DomainError.NotFound("No trainers found"));
            }
            return Result.Success(DomainSuccess<List<UserResult>>.OK(result.Select(x => new UserResult
            {
                UserEmail = x.UserEmail,
                UserUserName = x.UserUserName,
                UserFirstName = x.UserFirstName,
                UserLastName = x.UserLastName,
                UserPasswordHash = x.UserPasswordHash
            }).ToList(), "Trainers retrieved successfully"));
        }
    }
}
