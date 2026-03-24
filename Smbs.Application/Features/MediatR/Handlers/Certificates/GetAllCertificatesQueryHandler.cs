using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Queries.Certificates;
using Smbs.Application.Features.MediatR.Results.Certificates;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Certificates
{
    public class GetAllCertificatesQueryHandler(IRepository<Certificate> repository) : IRequestHandler<GetAllCerificatesQuery, IResult<DomainSuccess<List<CertificateResult>>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<List<CertificateResult>>, DomainError>> Handle(GetAllCerificatesQuery request, CancellationToken cancellationToken)
        {
            var result =await repository.GetAll();
            if (result == null)
            {
                return Result.Fail<List<CertificateResult>>(DomainError.NotFound("Cant be found"));
            }
            return Result.Success<List<CertificateResult>>(DomainSuccess<List<CertificateResult>>.OK(result.Select(a => new CertificateResult
            {
               CertificateNumber = a.CertificateNumber,
                CertificateUserId = a.CertificateUserId,
                GivingTime = a.CertificateGivingTime,
              Training=a.CertificateTraining,
              TrainingDate=a.CertificateTrainingDate,
              TypeOfCertificate=a.CertificateTypeOfCertificate,
              UserName=a.CertificateUser.UserUserName
            }).ToList(),"Found successfully"));
        }
    }
}
