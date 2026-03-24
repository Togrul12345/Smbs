using System;

namespace Smbs.Application.Features.MediatR.Results.Advice
{
    public class GetAllAdviceResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public DateTime Created { get; set; }
        public string Duration { get; set; }
    }
}
