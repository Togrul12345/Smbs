using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class Student:User
    {
        public bool HasCertificate { get; set; }
    }
}
