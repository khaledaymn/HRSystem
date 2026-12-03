using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Error
{
    public class OvertimeReportErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "An unexpected error occurred while retrieving the overtime report."
        };
    }
}
