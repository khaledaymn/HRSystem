using HRSystem.DTO.EmployeeDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class GetVacationsSuccessExample : IExamplesProvider<EmployeeVacationsDTO>
    {
        public EmployeeVacationsDTO GetExamples()
        {
            return new EmployeeVacationsDTO
            {
                EmployeeName = "Khaled Ayman",
                TotalVacationDays = 2.5,
                EmployeeVacationDetails = new List<EmployeeDetailsDTO>
                {
                    new EmployeeDetailsDTO { Date = "2025-03-01", Hours = 8.0 },
                    new EmployeeDetailsDTO { Date = "2025-03-15", Hours = 4.0 }
                }
            };
        }
    }
}
