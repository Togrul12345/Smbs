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
    public class GetByIdCertificateQueryHandler(IRepository<Certificate> repository) : IRequestHandler<GetCertificateByIdQuery, IResult<DomainSuccess<CertificateResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<CertificateResult>, DomainError>> Handle(GetCertificateByIdQuery request, CancellationToken cancellationToken)
        {
            var value =await repository.GetById(request.Id);
            if (value == null)
            {
                return Result.Fail<CertificateResult>(DomainError.NotFound("Cant be found"));
            }
            return Result.Success(DomainSuccess<CertificateResult>.OK(new CertificateResult
            {

                CertificateNumber = value.CertificateNumber,
                CertificateUserId = value.CertificateUserId,
                TypeOfCertificate = value.CertificateTypeOfCertificate,
                GivingTime = value.CertificateGivingTime,
                Training=value.CertificateTraining,
                TrainingDate = value.CertificateTrainingDate,
                UserName = value.CertificateUser.UserUserName
            }, "found successfully"));
        }
    }
}
