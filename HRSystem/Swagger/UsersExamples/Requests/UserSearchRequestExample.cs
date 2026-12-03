using HRSystem.DTO.EmployeeDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class UserSearchRequestExample : IExamplesProvider<PaginationDTO>
    {
        public PaginationDTO GetExamples()
        {
            return new PaginationDTO
            {
                PageNumber = 1,
                PageSize = 10,
                Name = "Ahmed", 
                Gender = "Male",
                Salary = 15000
            };
        }
    }
}
