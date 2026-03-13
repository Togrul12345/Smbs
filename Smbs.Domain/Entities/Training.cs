using Smbs.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Domain.Entities
{
    public class Training:BaseEntity<int>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public string GroupSize { get; set; }
        public string Language { get; set; }
        public string About { get; set; }
        public string CoveredTopics { get; set; }
        public string Schedule { get; set; }
        public string Address { get; set; }
        public string WorkOpportunity { get; set; }
        public TrainingType Type { get; set; }
    }
}
