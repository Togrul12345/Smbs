using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class ProgramDownloading:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string BrochureTitle { get; set; }
        public string PhoneNumber { get; set; }
    }
}
