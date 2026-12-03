using HRSystem.DTO.UserDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class UpdateSalaryRequestExample : IExamplesProvider<UpdateSalaryDTO>
    {
        public UpdateSalaryDTO GetExamples()
        {
            return new UpdateSalaryDTO
            {
                EmployeeId = "uuid-12345",
                NetSalary = 14500.75,
                Month = 3,
                Year = 2026
            };
        }
    }
}
