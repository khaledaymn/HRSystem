using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Error
{
    public class AttendanceLeaveDateErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "ToDate must be greater than or equal to FromDate."
        };
    }
}
