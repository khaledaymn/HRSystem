using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class AllVacationsNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Message = "No vacation records found for any employee." };
    }
}
