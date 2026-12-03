using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.ShiftsExamples.Responses.Error
{
    public class DeleteShiftNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Shift with ID 12 for EmployeeId emp-9912-guid not found or deletion failed.";
    }
}
