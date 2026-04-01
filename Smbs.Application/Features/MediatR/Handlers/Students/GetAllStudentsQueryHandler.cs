using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Queries.Students;
using Smbs.Application.Features.MediatR.Results.Students;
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
    public class GetAllStudentsQueryHandler(IRepository<User> repository) : IRequestHandler<GetAllStudentsQuery, IResult<DomainSuccess<List<StudentResult>>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<List<StudentResult>>, DomainError>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var result =await repository.GetAll();
            if (result == null)
            {
                return Result.Fail<List<StudentResult>>(DomainError.NotFound("No students found"));
            }
            return Result.Success(DomainSuccess<List<StudentResult>>.OK(result.Select(x => new StudentResult
            {
                UserEmail = x.UserEmail,
                UserUserName = x.UserUserName,
                UserFirstName = x.UserFirstName,
                UserLastName = x.UserLastName,
               
            }).ToList(), "Students retrieved successfully"));
        }
    }
}
