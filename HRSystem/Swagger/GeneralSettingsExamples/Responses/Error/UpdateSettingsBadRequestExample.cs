using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.GeneralSettingsExamples.Responses.Error
{
    public class UpdateSettingsBadRequestExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Rate of extra hour must be positive.";
    }
}
