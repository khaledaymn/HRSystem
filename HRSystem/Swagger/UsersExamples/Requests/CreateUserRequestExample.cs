using HRSystem.DTO.UserDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Requests
{
    public class CreateUserRequestExample : IExamplesProvider<CreateUserDTO>
    {
        public CreateUserDTO GetExamples()
        {
            return new CreateUserDTO
            {
                Name = "Khaled Ayman",
                Email = "k.ayman@hrsystem.com",
                Address = "Cairo, Egypt",
                DateOfBarth = new DateTime(1995, 5, 20),
                PhoneNumber = "+201098684485",
                Nationalid = "2950520XXXXXXX",
                Salary = 15000,
                Gender = "Male",
                DateOfWork = DateTime.Today,
                BranchId = 1,
                Password = "SecurePassword123!"
            };
        }
    }
}
