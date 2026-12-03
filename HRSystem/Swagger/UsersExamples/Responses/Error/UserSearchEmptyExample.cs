using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class UserSearchEmptyExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            success = true,
            message = "No users found.",
            data = new List<object>()
        };
    }
}
