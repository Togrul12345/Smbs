using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Smbs.Application.Features.MediatR.Results.Certificates;
using Smbs.Domain;
using Smbs.Domain.Entities;
using Smbs.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Commands.Certificates
{
    public class UpdateCertificateCommand : IRequest<IResult<DomainSuccess<UpdateCertificateResult>, DomainError>>
    {
        public int CertificateId { get; set; }
        public User CertificateUser { get; set; }
        public int CertificateUserId { get; set; }
        public string CertificateNumber { get; set; }
        public string TypeOfCertificate { get; set; }
        public string Training { get; set; }
        public string TrainingDate { get; set; }
        public string GivingTime { get; set; }
    }
    public class UpdateCertificateCommandValidator : AbstractValidator<UpdateCertificateCommand>
    {
        public UpdateCertificateCommandValidator()
        {
            RuleFor(x => x.CertificateId).NotEmpty().WithMessage("Sertifika Id'si boş bırakılamaz.");
            RuleFor(x => x.CertificateUserId).NotEmpty().WithMessage("Sertifika kullanıcı Id'si boş bırakılamaz.");
            RuleFor(x => x.CertificateNumber).NotEmpty().WithMessage("Sertifika numarası boş bırakılamaz.");
            RuleFor(x => x.TypeOfCertificate).NotEmpty().WithMessage("Sertifika türü boş bırakılamaz.");
            RuleFor(x => x.Training).NotEmpty().WithMessage("Eğitim bilgisi boş bırakılamaz.");
            RuleFor(x => x.TrainingDate).NotEmpty().WithMessage("Eğitim tarihi boş bırakılamaz.");
            RuleFor(x => x.GivingTime).NotEmpty().WithMessage("Veriliş tarihi boş bırakılamaz.");
        }
    }
}
