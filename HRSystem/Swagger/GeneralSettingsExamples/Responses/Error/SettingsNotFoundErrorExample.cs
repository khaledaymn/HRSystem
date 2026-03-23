using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.GeneralSettingsExamples.Responses.Error
{
    public class SettingsNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "General settings not found.";
    }
}
