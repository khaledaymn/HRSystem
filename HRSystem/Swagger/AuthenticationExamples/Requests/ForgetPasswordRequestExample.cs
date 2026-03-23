using HRSystem.DTO.AuthenticationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Requests
{
    public class ForgetPasswordRequestExample : IExamplesProvider<ForgetPasswordDTO>
    {
        public ForgetPasswordDTO GetExamples()
        {
            return new ForgetPasswordDTO
            {
                Email = "k.ayman@hrsystem.com"
            };
        }
    }
}
