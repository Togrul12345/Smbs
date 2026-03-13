using Smbs.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class Applyment:BaseEntity<int>
    {
        public string NameAndSurname { get; set; }
        public string PhoneNumber { get; set; }
        public TrainingType Type { get; set; }
        public string Email { get; set; }
        public string TrainingName { get; set; }
    }
}
