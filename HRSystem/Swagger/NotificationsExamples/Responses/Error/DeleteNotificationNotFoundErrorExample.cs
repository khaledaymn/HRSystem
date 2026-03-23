using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.NotificationsExamples.Responses.Error
{
    public class DeleteNotificationNotFoundErrorExample : IExamplesProvider<string>
    {
        public string GetExamples() => "Notification not found";
    }
}
