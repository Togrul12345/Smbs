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
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Handlers.Certificates
{
    public class CreateCertificateCommandHandler(IRepository<Certificate> repository) : IRequestHandler<CreateCertificateCommand, IResult<DomainSuccess<CreateCertificateResult>, DomainError>>
    {
        public async Task<IResult<DomainSuccess<CreateCertificateResult>, DomainError>> Handle(CreateCertificateCommand request, CancellationToken cancellationToken)
        {
           await repository.Create(new Certificate
            {
                CertificateNumber = request.CertificateNumber,
             
                CertificateUserId = request.CertificateUserId,
               CertificateGivingTime = request.GivingTime,
               CertificateTrainingDate = request.TrainingDate,
               CertificateTraining = request.Training,
               CertificateTypeOfCertificate = request.TypeOfCertificate,
                

            });
            return Result.Success(DomainSuccess<CreateCertificateResult>.OK(new CreateCertificateResult
            {
                CertificateNumber = request.CertificateNumber,
                CertificateUserId = request.CertificateUserId,
                GivingTime = request.GivingTime,
                TrainingDate = request.TrainingDate,
                Training = request.Training,
                TypeOfCertificate = request.TypeOfCertificate,
            }, "Certificate created successfully"));
        }
    }
}
