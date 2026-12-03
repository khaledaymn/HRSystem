using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.DTO.BranchDTOs;
using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Responses.Success
{
    public class ResetPasswordSuccessExample : IExamplesProvider<AuthenticationDTO>
    {
        public AuthenticationDTO GetExamples()
        {
            return new AuthenticationDTO
            {
                Message = "Password Reset Successful",
                Token = "eyJhbGciOiJIUzI1Ni...",
                Id = "emp-v9-105",
                Name = "Ahmed Ali",
                Roles = new List<string> { "Employee" },
                Branch = new BranchDTO { Name = "Main HQ", Radius = 200 },
                Shift = new List<ShiftDTO> { new ShiftDTO { StartTime = "08:00", EndTime = "16:00" } }
            };
        }
    }
}
