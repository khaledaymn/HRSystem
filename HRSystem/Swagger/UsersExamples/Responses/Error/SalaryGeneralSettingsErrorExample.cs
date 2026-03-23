using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class SalaryGeneralSettingsErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Message = "General settings not found."
        };
    }
}
