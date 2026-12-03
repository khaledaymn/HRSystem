using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Success
{
    public class DeleteShiftSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Shift deleted successfully.";
    }
}
