using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class Certificate
    {
        public int CertificateId { get; set; }
        public User CertificateUser { get; set; }
        public int CertificateUserId { get; set; }
        public string CertificateNumber { get; set; }
        public string CertificateTypeOfCertificate { get; set; }
        public string CertificateTraining { get; set; }
        public string CertificateTrainingDate { get; set; }
        public string CertificateGivingTime { get; set; }
    }
}
