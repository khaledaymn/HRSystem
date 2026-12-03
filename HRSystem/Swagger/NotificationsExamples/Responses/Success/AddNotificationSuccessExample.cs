using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.NotificationsExamples.Responses.Success
{
    public class AddNotificationSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Notification added successfully";
    }
}
