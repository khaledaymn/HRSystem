using HRSystem.DTO.UserDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class EditUserRequestExample : IExamplesProvider<UpdateUserDTO>
    {
        public UpdateUserDTO GetExamples()
        {
            return new UpdateUserDTO
            {
                Id = "emp-uuid-123",
                Name = "Ahmed Ali Updated",
                Salary = 20000.0,
                BranchId = 5
            };
        }
    }
}
