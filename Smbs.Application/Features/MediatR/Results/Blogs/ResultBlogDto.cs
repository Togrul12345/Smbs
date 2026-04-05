using Smbs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Application.Features.MediatR.Results.Blogs
{
    public class ResultBlogDto
    {
        public int BlogId { get; set; }
        public string BlogTitle { get; set; }
        public string BlogDescription { get; set; }
        public string Result { get; set; }
        public string BlogImage { get; set; }
        public List<BlogModule> BlogModules { get; set; }
    }
}
