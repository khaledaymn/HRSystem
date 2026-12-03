using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class SalaryEmployeeNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "No salary records found for EmployeeId: emp-99"
        };
    }
}
