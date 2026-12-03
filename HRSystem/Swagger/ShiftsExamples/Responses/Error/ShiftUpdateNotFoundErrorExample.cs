using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class ShiftUpdateNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Shift not found or update failed.";
    }
}
