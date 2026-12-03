using HRSystem.DTO.NotificationDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.NotificationsExamples.Requests
{
    public class AddNotificationRequestExample : IExamplesProvider<AddNotificationDTO>
    {
        public AddNotificationDTO GetExamples() => new AddNotificationDTO
        {
            EmployeeId = "uuid-7721-ahmed",
            Name = "Ahmed Ali",
            StartTime = "09:00 AM",
            EndTime = "05:00 PM",
            Message = "Your attendance record is missing an exit timestamp.",
            ShiftId = 12
        };
    }
}
