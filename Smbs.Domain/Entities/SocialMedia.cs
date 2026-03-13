using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class SocialMedia:BaseEntity<int>
    {
        public string Name { get; set; }
        public string Icon { get; set; }
    }
}
