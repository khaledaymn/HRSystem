using HRSystem.DTO.EmployeeDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class GetSalaryDetailsSuccessExample : IExamplesProvider<SalaryDetailsDTO>
    {
        public SalaryDetailsDTO GetExamples()
        {
            return new SalaryDetailsDTO
            {
                EmployeeName = "Ahmed Ali",
                BaseSalary = 12000.0,
                OverTime = 10.0,
                OverTimeSalary = 500.0,
                LateTime = 1.0,
                LateTimeSalary = 50.0,
                NumberOfAbsentDays = 0,
                AbsentDaysSalary = 0,
                SalesPercentage = 1000,
                FridaySalary = 200,
                TotalSalary = 13650.0,
                Month = 3,
                Year = 2026
            };
        }
    }
}
