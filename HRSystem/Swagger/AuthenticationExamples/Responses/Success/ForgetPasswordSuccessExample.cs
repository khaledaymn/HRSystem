using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Responses.Success
{
    public class ForgetPasswordSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Forget password request completed successfully for email: k.ayman@hrsystem.com";
    }
}
