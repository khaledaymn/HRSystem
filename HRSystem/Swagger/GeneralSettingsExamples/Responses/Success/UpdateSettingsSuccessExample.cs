using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.GeneralSettingsExamples.Responses.Success
{
    public class UpdateSettingsSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            message = "General settings updated successfully."
        };
    }
}
