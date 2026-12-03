using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class ShiftEmployeeNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples()
        {
            return "Employee with the provided ID was not found in the system.";
        }
    }
}
