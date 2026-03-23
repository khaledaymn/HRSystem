using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class UserSearchSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            success = true,
            message = "Users retrieved successfully.",
            data = new List<object>
            {
                new {
                    id = "u-77-x",
                    name = "Ahmed Mohamed",
                    email = "ahmed.m@company.com",
                    phoneNumber = "01023456789",
                    nationalId = "29001011234567",
                    salary = 15000.0,
                    gender = "Male",
                    hiringDate = "2023-05-10",
                    dateOfBarth = "1990-01-01",
                    roles = new[] { "Employee" },
                    shift = new { id = 1, name = "Morning Shift", startTime = "08:00", endTime = "16:00" },
                    branch = new { id = 2, name = "Cairo Branch", location = "Maadi" }
                },
            }
        };
    }
}
