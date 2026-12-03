using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Responses.Error
{
    public class LoginErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Email or Password is incorrect!";
    }
}
