using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Success
{
    public class AllVacationsSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new List<object>
        {
            new 
            { 
                EmployeeName = "Ahmed Mohamed", 
                TotalVacationDays = 3.5 
            },
            new 
            { 
                EmployeeName = "Sara Hassan", 
                TotalVacationDays = 1.0 
            },
            new 
            { 
                EmployeeName = "John Doe", 
                TotalVacationDays = 0.0 
            }
        };
    }
}
