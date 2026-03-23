using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Responses.Error
{
    public class ForgetPasswordErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Email is not registered!";
    }
}
