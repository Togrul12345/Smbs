namespace Smbs.Application.Features.MediatR.Results.Applyments
{
    public class GetApplymentByIdResult
    {
        public int Id { get; set; }
        public string NameAndSurname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string TrainingName { get; set; }
      
    }
}
