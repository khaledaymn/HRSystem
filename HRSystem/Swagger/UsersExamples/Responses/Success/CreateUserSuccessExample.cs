using HRSystem.DTO.AuthenticationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class CreateUserSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            Success = true,
            Message = "User created successfully!",
            Data = new AuthenticationDTO
            {
                Id = "guid-123",
                Name = "Khaled Ayman",
                Roles = new[] { "User" }
            }
        };
    }
}
