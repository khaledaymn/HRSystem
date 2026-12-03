using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class ShiftFormatErrorExample : IExamplesProvider<string>
    {
        public string GetExamples()
        {
            return "Failed to create shift. Please check the provided data (Ensure format is H:mm and employee exists).";
        }
    }
}
