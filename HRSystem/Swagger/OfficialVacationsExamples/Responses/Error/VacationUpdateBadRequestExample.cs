using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Error
{
    public class VacationUpdateBadRequestExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Invalid vacation day format. Please provide a valid date (e.g., 'yyyy-MM-dd')."
        };
    }
}
