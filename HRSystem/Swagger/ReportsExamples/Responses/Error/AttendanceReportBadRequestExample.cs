using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Error
{
    public class AttendanceReportBadRequestExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = false,
            Message = "An error occurred while retrieving the attendance report.",
            Error = "Page number and page size must be greater than zero."
        };
    }
}
