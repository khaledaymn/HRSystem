using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class SalariesNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Message = "No salary records found for any employee." };
    }
}
