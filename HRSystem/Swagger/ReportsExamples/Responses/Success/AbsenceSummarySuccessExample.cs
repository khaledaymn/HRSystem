using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ReportsExamples.Responses.Success
{
    public class AbsenceSummarySuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Data = new[] {
            new {
                EmployeeId = "user-v4-7721",
                EmployeeName = "Ahmed Mohamed",
                TotalHours = 16.0,
                OtherData = new { Hours = 8.0, Date = "2026-03-05" }
            }
        }
        };
    }
}
