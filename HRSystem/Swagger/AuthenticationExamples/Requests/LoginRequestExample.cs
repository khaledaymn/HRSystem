using HRSystem.DTO.AuthenticationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Requests
{
    public class LoginRequestExample : IExamplesProvider<LoginDTO>
    {
        public LoginDTO GetExamples()
        {
            return new LoginDTO
            {
                Email = "admin@hrsystem.com",
                Password = "SecurePassword123!"
            };
        }
    }
}
