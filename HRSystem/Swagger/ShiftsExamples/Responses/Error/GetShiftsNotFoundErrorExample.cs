using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class GetShiftsNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "No shifts found for EmployeeId emp-7721-v4.";
    }
}
