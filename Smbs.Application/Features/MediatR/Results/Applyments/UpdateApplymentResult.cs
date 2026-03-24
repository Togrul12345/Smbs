namespace Smbs.Application.Features.MediatR.Results.Applyments
{
    public class UpdateApplymentResult
    {
        public int Id { get; set; }
        public string NameAndSurname { get; set; }
        public string PhoneNumber { get; set; }
        public int Type { get; set; }
        public string Email { get; set; }
        public string TrainingName { get; set; }
    }
}
