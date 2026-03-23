using HRSystem.DTO.AuthenticationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Requests
{
    public class ResetPasswordRequestExample : IExamplesProvider<ResetPasswordDTO>
    {
        public ResetPasswordDTO GetExamples()
        {
            return new ResetPasswordDTO
            {
                Email = "ahmed.ali@hrsystem.com",
                Token = "QjYyMzU2Q... (Reset Token)",
                Password = "StrongPassword@2025"
            };
        }
    }
}
