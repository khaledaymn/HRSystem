using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class ShiftDurationErrorExample : IExamplesProvider<string>
    {
        public string GetExamples()
        {
            return "Invalid shift duration: Shift cannot be zero or exceed 24 hours.";
        }
    }
}
