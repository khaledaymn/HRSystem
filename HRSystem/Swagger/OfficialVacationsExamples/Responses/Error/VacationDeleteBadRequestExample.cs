using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Error
{
    public class VacationDeleteBadRequestExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "An error occurred while deleting the official vacation.",
            Error = "Vacation ID must be a positive integer."
        };
    }
}
