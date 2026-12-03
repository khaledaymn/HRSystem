using HRSystem.DTO.EmployeeDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class AllSalariesSuccessExample : IExamplesProvider<List<EmployeesWithSalaryDTO>>
    {
        public List<EmployeesWithSalaryDTO> GetExamples()
        {
            return new List<EmployeesWithSalaryDTO>
            {
                new EmployeesWithSalaryDTO { EmployeeId = "uuid-1", EmployeeName = "Ahmed Ali", NetSalary = 12500.50 },
                new EmployeesWithSalaryDTO { EmployeeId = "uuid-2", EmployeeName = "Sara Hassan", NetSalary = 15000.00 }
            };
        }
    }
}
