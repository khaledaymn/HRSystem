using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Success
{
    public class UpdateShiftSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Shift updated successfully.";
    }
}
