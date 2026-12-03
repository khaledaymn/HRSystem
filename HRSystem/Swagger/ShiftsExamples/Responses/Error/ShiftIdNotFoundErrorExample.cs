using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class ShiftIdNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Shift with ID 15 not found.";
    }
}
