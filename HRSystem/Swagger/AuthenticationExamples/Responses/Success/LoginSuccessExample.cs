using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.DTO.BranchDTOs;
using HRSystem.DTO.ShiftDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.AuthenticationExamples.Responses.Success
{
    public class LoginSuccessExample : IExamplesProvider<AuthenticationDTO>
    {
        public AuthenticationDTO GetExamples()
        {
            return new AuthenticationDTO
            {
                Message = "Login Successful",
                Id = "emp-7721-v4",
                Name = "Ahmed Ali",
                Email = "ahmed.ali@hrsystem.com",
                Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...", // Mock Token
                Roles = new List<string> { "Employee", "Manager" },
                Salary = 12500.0,
                HiringDate = "2023/10/01",
                DateOfBarth = "1992/04/12",
                Gender = "Male",
                Branch = new BranchDTO
                {
                    Id = 1,
                    Name = "Cairo Branch",
                    Latitude = 30.0444,
                    Longitude = 31.2357,
                    Radius = 150.0
                },
                Shift = new List<ShiftDTO>
                    {
                        new ShiftDTO { Id = 1, StartTime = "08:00", EndTime = "16:00" }
                    }
            };
        }

    }
}
