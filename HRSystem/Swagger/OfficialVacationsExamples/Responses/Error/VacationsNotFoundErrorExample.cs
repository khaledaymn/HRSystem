using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.OfficialVacationsExamples.Responses.Error
{
    public class VacationsNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "No official vacations found in the database."
        };
    }
}
