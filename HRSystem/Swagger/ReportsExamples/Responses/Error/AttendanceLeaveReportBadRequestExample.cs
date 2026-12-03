using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Error
{
    public class AttendanceLeaveReportBadRequestExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "Invalid pagination data provided.",
            Errors = new[] { "PageSize must be greater than zero.", "PageNumber must be greater than zero." }
        };
    }
}
