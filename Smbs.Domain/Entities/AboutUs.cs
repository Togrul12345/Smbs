using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class AboutUs:BaseEntity<int>
    {
        public string Title { get; set; }
        public string Content { get; set; }
    }
}
