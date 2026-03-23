using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class VacationNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Message = "No vacation records found for EmployeeId: emp-123" };
    }
}
