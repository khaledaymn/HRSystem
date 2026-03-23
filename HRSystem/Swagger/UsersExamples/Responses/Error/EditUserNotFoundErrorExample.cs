using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    // 404 Not Found
    public class EditUserNotFoundErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new { Success = false, Message = "User with ID 'emp-uuid-123' not found or could not be updated." };
    }
}
