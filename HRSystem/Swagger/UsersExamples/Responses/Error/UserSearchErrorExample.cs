using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.UsersExamples.Responses.Error
{
    public class UserSearchErrorExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            success = false,
            message = "An error occurred while retrieving users.",
            error = "Timeout occurred while querying the database" 
        };
    }
}
