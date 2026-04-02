using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Commands.Certificates;
using Smbs.Application.Features.MediatR.Results.Certificates;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Interfaces;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Certificates
{
    public class UpdateCertificateCommandHandler(IRepository<Certificate> repository) : IRequestHandler<UpdateCertificateCommand, IResult<DomainSuccess<UpdateCertificateResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<UpdateCertificateResult>, DomainError>> Handle(UpdateCertificateCommand request, CancellationToken cancellationToken)
        {
            var result = await repository.GetById(request.CertificateId);
            if (result == null)
            {
                return Result.Fail<UpdateCertificateResult>(DomainError.NotFound("Cant be found"));
            }
            else
            {
                result.CertificateTrainingDate = request.TrainingDate;
                result.CertificateTraining = request.Training;
                result.CertificateNumber = request.CertificateNumber;
                result.CertificateNumber = request.CertificateNumber;
                result.CertificateUserId = request.CertificateUserId;
                result.CertificateTypeOfCertificate = request.TypeOfCertificate;
                
                await repository.Update(result);
                return Result.Success(DomainSuccess<UpdateCertificateResult>.OK(new UpdateCertificateResult
                {
                    CertificateNumber = result.CertificateNumber,
                    Training = result.CertificateTraining,
                    CertificateUserId = result.CertificateUserId,
                    GivingTime = result.CertificateGivingTime,
                    TrainingDate = result.CertificateTrainingDate,
                    TypeOfCertificate = result.CertificateTypeOfCertificate,

                  

                }, "Updated successfully"));
            }
        }
    }
}
