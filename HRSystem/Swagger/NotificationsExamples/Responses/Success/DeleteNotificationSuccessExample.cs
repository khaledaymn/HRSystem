using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.NotificationsExamples.Responses.Success
{
    public class DeleteNotificationSuccessExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Notification deleted successfully";
    }
}
