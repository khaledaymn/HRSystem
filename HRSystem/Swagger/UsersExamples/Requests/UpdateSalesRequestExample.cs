using HRSystem.DTO.UserDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class UpdateSalesRequestExample : IExamplesProvider<UpdateSalesPresentageDTO>
    {
        public UpdateSalesPresentageDTO GetExamples()
        {
            return new UpdateSalesPresentageDTO
            {
                EmployeeId = "uuid-employee-55",
                SalesPercentage = 2000.50m,
                FridaySalary = 300.00m,
                Month = 3,
                Year = 2026
            };
        }
    }
}
